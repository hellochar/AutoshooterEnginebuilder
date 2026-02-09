using System;
using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using static SpellExtensions;

[CreateAssetMenu]
public class Spell : ScriptableObject {
  public Sprite icon;

  public Stats stats;

  [SerializeReference, SubclassSelector]
  public SpellEffect effect;

  // a multiline string of progression modifiers, each one in the form of "amount: 1,1,2,2,3,3,4"
  [Multiline]
  public string progressString;

  [NaughtyAttributes.ReadOnly]
  public SpellModifier[] levelStats;

  // take a string like "amount: 1,1,2,2,3,3,4" and parse it
  private static readonly Regex PROGRESS_REGEX = new Regex(@"(\w+): (.+)", RegexOptions.Compiled);
  private static (string, float[]) ParseProgressString(string line) {
    var match = PROGRESS_REGEX.Match(line);
    var statName = match.Groups[1].Value;
    var valueStrings = match.Groups[2].Value.Split(',');
    var values = valueStrings.Select(float.Parse).ToArray();
    return (statName, values);
  }

  void OnValidate() {
    // convert each line into an array of numbers
    // an array of (stat name, float[] values)
    // var progressStrings = progressString.Split('\n').Select(ParseProgressString);
    // // we want to transpose the progress strings into an array of Stats
    // int maxLevel = progressStrings.Max(pair => pair.Item2.Length);
    // levelStats = new SpellModifier[maxLevel];
    // for (int level = 0; level < maxLevel; level++) {
    //   var newStats = stats.Clone();
    //   foreach (var (statName, values) in progressStrings) {
    //     var clampedIndex = Mathf.Clamp(level, 0, values.Length - 1);
    //     float value = values[clampedIndex];
    //     newStats = newStats.With(statName, value);
    //   }
    //   levelStats[level] = ScriptableObject.CreateInstance<SpellModifier>();
    //   levelStats[level].statAdd = stats;
    // }
  }

  private void OnEnable() {
    if (icon != null) {
      // Texture2D texture = icon.texture;
      // UnityEditor.EditorGUIUtility.SetIconForObject(this, texture);
    }
  }
}

public delegate void SpellCast(SpellInstance instance);

public interface SpellEffect {
  public void Begin(SpellInstance instance) { }
  public void Cast(SpellInstance instance);
  public void End(SpellInstance instance) { }

  public virtual IEnumerator Routine(SpellInstance instance) {
    Begin(instance);
    if (instance.stats.cooldown > 0) {
      while (true) {
        yield return new WaitForSeconds(instance.stats.cooldown);
        instance.Cast();
      }
    }
  }
}

[Serializable]
public enum ETargetSelector {
  NearestEnemy,
  RandomEnemy,
  RandomOnRangeEdge,
  RandomInRange,
  EvenAngles,
}

[Serializable]
public class CastOther : SpellEffect {
  public Vector2Int offset;
  public void Cast(SpellInstance instance) {
    var grid = PlayerController.instance.grid;
    Vector2Int targetPos = instance.entity.position + offset;
    if (grid.InBounds(targetPos)) {
      var otherSpell = grid[targetPos]?.spell;
      otherSpell?.effect.Cast(instance);
    }
  }
}


[Serializable]
[MovedFrom(false, null, null, "ShootAtNearestEnemy")]
public class ShootAt : SpellEffect {
  public ETargetSelector targetSelector;
  public GameObject projectile;

  public void Cast(SpellInstance instance) {
    instance.StartCoroutine(Routine());
    IEnumerator Routine() {
      var start = instance.transform.position;

      var enemies = instance.GetTargets(targetSelector, start, (int) instance.stats.amount);
      for (var i = 0; i < instance.stats.amount; i++) {
        var target = enemies.ElementAtOrDefault(i);
        float angle = UnityEngine.Random.Range(0, 360f);

        var here = instance.transform.position;
        if (target != default) {
          angle = Mathf.Atan2(target.y - here.y, target.x - here.x) * Mathf.Rad2Deg;
        }
        instance.SpellInstantiate(projectile, here, Quaternion.Euler(new Vector3(0, 0, angle)));
        yield return new WaitForSeconds(instance.stats.interval);
      }
    }
  }
}

[Serializable]
[MovedFrom(false, null, null, "SpawnDamageField")]
public class SpawnAt : SpellEffect {
  public ETargetSelector targetSelector;
  public GameObject prefab;
  public void Cast(SpellInstance instance) {
    foreach (var target in instance.GetTargets(targetSelector, instance.transform.position, (int) instance.stats.amount)) {
      instance.SpellInstantiate(prefab, target, Quaternion.identity);
    }
  }
}

[Serializable]
public class SpawnCluster : SpellEffect {
  public ETargetSelector targetSelector;
  public GameObject prefab;
  public void Cast(SpellInstance instance) {
    instance.StartCoroutine(Routine(instance));
  }

  IEnumerator Routine(SpellInstance instance) {
    var target = instance.GetTargets(targetSelector, instance.transform.position, 1).First();
    var positions = new Vector3[(int)instance.stats.amount];
    positions[0] = target;

    // fill rest of positions with random points around target
    float startAngle = UnityEngine.Random.Range(0, 360);
    for (int i = 1; i < instance.stats.amount; i++) {
      // make vector of magnitude instance.stats.size and angle startAngle + 60 * i
      var degrees = startAngle + 60 * i;
      var offset = new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad)) * instance.stats.size;
      positions[i] = target + offset.z(0);
    }

    foreach (var position in positions) {
      instance.SpellInstantiate(prefab, instance.transform.position + position, prefab.transform.rotation);
      yield return new WaitForSeconds(instance.stats.interval);
    }
  }
}

[Serializable]
public class CastPerDistance : SpellEffect {
  [SerializeReference, SubclassSelector]
  public SpellEffect effect;
  // Vector3 lastPos;
  public void Begin(SpellInstance instance) {
    instance.variables.Add("lastPos", instance.transform.position);
    // lastPos = instance.transform.position;
  }

  public void Cast(SpellInstance instance) {
    var pos = instance.transform.position;
    var lastPos = (Vector3) instance.variables["lastPos"];
    if ((pos - lastPos).magnitude > instance.stats.distancePerCast) {
      instance.variables["lastPos"] = pos;
      effect.Cast(instance);
    } else {
      // refund mana
      PlayerController.instance.Mana += instance.stats.manaCost;
    }
  }
}

[Serializable]
public class DebuffEnemies : SpellEffect {
  public GameObject prefab;
  public void Cast(SpellInstance instance) {
    var frostNova = instance.SpellInstantiate(prefab, instance.transform.position, Quaternion.identity);
    frostNova.GetComponent<TriggerListener>().onHit += (Enemy enemy) => enemy.Freeze(instance.stats.debuffDuration);
  }
}

[Serializable]
public class SprayEffect : SpellEffect {
  public GameObject projectile;
  public void Cast(SpellInstance instance) {
    instance.StartCoroutine(SprayRoutine());
    IEnumerator SprayRoutine() {
      for (int i = 0; i < instance.stats.amount; i++) {
        var direction = UnityEngine.Random.Range(0, 360);
        instance.SpellInstantiate(projectile, instance.transform.position, Quaternion.Euler(0, 0, direction));
        yield return new WaitForSeconds(instance.stats.interval);
      }
    }
  }
}

[Serializable]
public class EchoEffect : SpellEffect {
  [SerializeReference, SubclassSelector]
  public SpellEffect spell;

  public void Cast(SpellInstance instance) {
    instance.StartCoroutine(Routine());
    IEnumerator Routine() {
      for (int i = 0; i < instance.stats.amount; i++) {
        spell.Cast(instance);
        yield return new WaitForSeconds(instance.stats.interval);
      }
    }
  }
}

[Serializable]
public class TotemEffect : SpellEffect {
  public Spell spell;

  public GameObject totem;

  public void Cast(SpellInstance instance) {
    // var randomAdjacentSpell = instance.entity.grid.FindCluster(instance.entity).GetNeighborsEntities().Select(e => e.spell).NotNull().PickRandom();
    var randomAdjacentSpell = instance.entity.grid.Entities.Where(e => e.spell != null && !(e.spell.effect is TotemEffect)).PickRandom();

    for (int i = 0; i < instance.stats.amount; i++) {
      var nearbyPosition = UnityEngine.Random.insideUnitCircle * instance.stats.range;
      var go = instance.SpellInstantiate(totem, instance.transform.position + new Vector3(nearbyPosition.x, nearbyPosition.y, 0), Quaternion.identity);
      go.AddComponent<SpellInstance>().Configure(instance.context, randomAdjacentSpell);
    }
  }
}

[Serializable]
public class MeleeWeaponEffect : SpellEffect {
  public GameObject weaponPrefab;

  public void Begin(SpellInstance instance) {
    // for (int i = 0; i < instance.stats.amount; i++) {
    //   // regular polygon points
    //   var angle = 360 / instance.stats.amount * i;
    //   var position = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * instance.stats.range;
    //   var rotation = Quaternion.Euler(0, 0, angle);
    //   instance.variables.Add("weapon" + i, instance.SpellInstantiate(weaponPrefab, instance.transform.position + position, rotation));
    // }
    instance.variables.Add("weapon", instance.SpellInstantiate(weaponPrefab, instance.transform.position, Quaternion.identity));
  }

  public void Cast(SpellInstance instance) {
    // for (int i = 0; i < instance.stats.amount; i++) {
    //   instance.variables["weapon" + i].GetComponent<MeleeWeapon>()?.Attack();
    // }
    (instance.variables["weapon"] as GameObject).GetComponent<MeleeWeapon>()?.Attack();
  }
}

[Serializable]
public class PersistentSpawn : SpellEffect {
  public GameObject gameObject;
  public void Begin(SpellInstance instance) {
    instance.variables.Add("persistent", instance.SpellInstantiate(gameObject, instance.transform.position, Quaternion.identity));
  }

  public void Cast(SpellInstance instance) {
  }
}


[Serializable]
public class ChainLightning : SpellEffect {
  public GameObject lightning;
  public void Cast(SpellInstance instance) {
    instance.StartCoroutine(Routine(instance));
  }

  IEnumerator Routine(SpellInstance instance) {
    var oldPos = instance.transform.position;
    var target = GetTarget(instance, oldPos);

    for (int i = 0; i < instance.stats.amount && target != null; i++) {
      var sfx = instance.SpellInstantiate(lightning, oldPos, Quaternion.identity);
      sfx.GetComponent<TargetBounce>().target = target.gameObject;
      target.GetComponent<Enemy>().Damage(instance.stats.damage);

      var targetPosition = target.transform.position;
      var now = Time.time;
      while (Time.time - now < instance.stats.interval) {
        if (target != null) {
          targetPosition = target.transform.position;
        }
        yield return new WaitForEndOfFrame();
      }

      oldPos = targetPosition;
      target = GetTarget(instance, oldPos);
    }
  }

  private static Enemy GetTarget(SpellInstance instance, Vector3 oldPos) {
    return RandomEnemy(oldPos, instance.stats.range);
  }
}
