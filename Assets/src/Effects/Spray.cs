using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// at regular intervals, spray projectiles in random directions
// TODO maybe turn into a modifier
public class Spray : Effect {
  public GameObject projectile;
  public float cooldown = 6.0f;
  public float amount = 20;
  public float damage = 6;
  public float speed = 12;
  public float distance = 5.0f;
  public float interval = 0.1f;

  void Start() {
    StartCoroutine(Routine());
  }

  IEnumerator Routine() {
    while (true) {
      yield return new WaitForSeconds(cooldown);
      StartCoroutine(SprayRoutine());
    }
  }

  private IEnumerator SprayRoutine() {
    for (int i = 0; i < amount; i++) {
      var direction = UnityEngine.Random.Range(0, 360);
      var missile = this.ShootProjectile(projectile, transform.position, direction, speed);
      missile.GetComponent<Projectile>().damage = damage;
      missile.GetComponent<Projectile>().lifetime = distance / speed;
      yield return new WaitForSeconds(interval);
    }
  }
}
