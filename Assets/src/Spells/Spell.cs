using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using static SpellExtensions;

[CreateAssetMenu]
public class Spell : ScriptableObject {
  public Sprite icon;

  public Stats stats;

  [SerializeReference, SubclassSelector]
  public SpellEffect effect;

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
}

[Serializable]
public class ShootAtNearestEnemy : SpellEffect {
  public GameObject projectile;
  public void Cast(SpellInstance instance) {
    var enemies = NearestEnemies(instance.transform.position); // .Take((int)instance.stats.amount + 1);
    // foreach (var enemy in enemies) {
    for (var i = 0; i < instance.stats.amount + 1; i++) {
      var enemy = enemies.ElementAtOrDefault(i);
      if (enemy != null) {
        ShootProjectile(projectile, instance.transform.position, enemy.transform.position, instance.stats);
      } else {
        // shoot in random direction
        ShootProjectile(projectile, instance.transform.position, UnityEngine.Random.Range(0, 360), instance.stats);
      }
    }
  }
}

[Serializable]
public class SpawnDamageField : SpellEffect {
  public GameObject prefab;
  public void Cast(SpellInstance instance) {
    for (int i = 0; i < instance.stats.amount; i++) {
      var nearbyPosition = UnityEngine.Random.insideUnitCircle * instance.stats.range;
      var cloud = UnityEngine.Object.Instantiate(prefab, instance.transform.position + new Vector3(nearbyPosition.x, nearbyPosition.y, 0), Quaternion.identity);
      cloud.GetComponent<DamageField>().Initialize(instance.stats);
    }
  }
}

[Serializable]
public class CastPerDistance : SpellEffect {
  [SerializeReference, SubclassSelector]
  public SpellEffect effect;
  Vector3 lastPos;
  public void Begin(SpellInstance instance) {
    lastPos = instance.transform.position;
  }

  public void Cast(SpellInstance instance) {
    var pos = instance.transform.position;
    if ((pos - lastPos).magnitude > instance.stats.distancePerCast) {
      lastPos = pos;
      effect.Cast(instance);
    }
  }
}

[Serializable]
public class DebuffEnemies : SpellEffect {
  public GameObject prefab;
  public void Cast(SpellInstance instance) {
    var frostNova = UnityEngine.Object.Instantiate(prefab, instance.transform.position, Quaternion.identity);
    frostNova.transform.localScale = new Vector3(instance.stats.size, instance.stats.size, 1);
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
        var missile = ShootProjectile(projectile, instance.transform.position, direction, instance.stats);
        yield return new WaitForSeconds(instance.stats.interval);
      }
    }
  }
}

[Serializable]
public class LightningStrikeEffect : SpellEffect {
  public GameObject sfx;
  public void Cast(SpellInstance instance) {
    for (int i = 0; i < instance.stats.amount; i++) {
      var randomEnemy = SpellExtensions.RandomEnemy();
      if (randomEnemy != null) {
        // create a lightning SFX at the enemy's position
        // TODO make this a generic "spawn object at enemy position"
        // and make the object have a circle trigger and a "deal damage on hit"
        // and have a lifetime that's synced to an SFX animation
        var lightning = UnityEngine.Object.Instantiate(sfx, randomEnemy.transform.position, Quaternion.identity);
        randomEnemy.GetComponent<Enemy>().Damage(instance.stats.damage);
      }
    }
  }
}
