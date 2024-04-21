using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MagicMissile : Effect {
  public GameObject projectile;
  public float damage = 6;
  public float cooldown = 0.4f;
  public float speed = 12;
  void Start() {
    StartCoroutine(MagicMissileRoutine());
  }

  IEnumerator MagicMissileRoutine() {
    while (true) {
      yield return new WaitForSeconds(cooldown);
      var nearestEnemy = this.NearestEnemy(transform.position);
      if (nearestEnemy != null) {
        var missile = this.ShootProjectile(projectile, transform.position, nearestEnemy.transform.position, speed);
        missile.GetComponent<Projectile>().damage = damage;
      }
    }
  }
}
