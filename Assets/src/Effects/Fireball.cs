using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Fireball : Effect {
  public GameObject projectile;
  // Start is called before the first frame update
  void Start() {
    StartCoroutine(FireballRoutine());
  }
// every second, fire a Fireball projectile at the nearest enemy

  IEnumerator FireballRoutine() {
    while (true) {
      yield return new WaitForSeconds(1.0f);
      var nearestEnemy = this.NearestEnemy(transform.position);
      if (nearestEnemy != null) {
        this.ShootProjectile(projectile, transform.position, nearestEnemy.transform.position, 5);
      }
    }
  }
}
