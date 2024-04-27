using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class DamageOnHit : MonoBehaviour {
  public float damage;

  HashSet<Enemy> damagedEnemies = new ();
  public void Initialize(Stats stats) {
    this.damage = stats.damage;
  }

  void OnTriggerEnter2D(Collider2D other) {
    var enemy = other.GetComponent<Enemy>();
    if (enemy != null && !damagedEnemies.Contains(enemy)) {
      enemy.Damage(damage);
      damagedEnemies.Add(enemy);
    }
  }
}
