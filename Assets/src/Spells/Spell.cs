using System;
using System.Collections;
using UnityEngine;
using static SpellExtensions;

[CreateAssetMenu(fileName = "New Spell", menuName = "ScriptableObjects/Spell")]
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

  public virtual IEnumerator Routine(SpellInstance instance) {
    effect.Begin(instance);
    while (true) {
      if (instance.stats.cooldown > 0) {
        yield return new WaitForSeconds(instance.stats.cooldown);
      } else {
        yield return new WaitForEndOfFrame();
      }
      effect.Cast(instance);
    }
  }
}

public interface SpellEffect {
  public void Begin(SpellInstance instance) { }
  public void Cast(SpellInstance instance);
}

[Serializable]
public class ShootAtNearestEnemy : SpellEffect {
  public GameObject projectile;
  public void Cast(SpellInstance instance) {
    var nearestEnemy = NearestEnemy(instance.transform.position);
    if (nearestEnemy != null) {
      var missile = ShootProjectile(projectile, instance.transform.position, nearestEnemy.transform.position, instance.stats.speed);
      missile.GetComponent<Projectile>().Initialize(instance.stats);
    }
  }
}

[Serializable]
public class SpawnDamageField : SpellEffect {
  public GameObject prefab;
  public void Cast(SpellInstance instance) {
    var nearbyPosition = UnityEngine.Random.insideUnitCircle * instance.stats.range;
    var cloud = UnityEngine.Object.Instantiate(prefab, instance.transform.position + new Vector3(nearbyPosition.x, nearbyPosition.y, 0), Quaternion.identity);
    cloud.GetComponent<DamageField>().Initialize(instance.stats.damagePerSecond, instance.stats.duration, instance.stats.size);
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
        var missile = ShootProjectile(projectile, instance.transform.position, direction, instance.stats.speed);
        missile.GetComponent<Projectile>().damage = instance.stats.damage;
        missile.GetComponent<Projectile>().lifetime = instance.stats.duration;
        yield return new WaitForSeconds(instance.stats.interval);
      }
    }
  }
}

[Serializable]
public class LightningStrikeEffect : SpellEffect {
  public GameObject sfx;
  public void Cast(SpellInstance instance) {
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
