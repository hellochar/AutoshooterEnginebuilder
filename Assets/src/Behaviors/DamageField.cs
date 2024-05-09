using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class DamageField : SpellMonoBehaviour {
  [ReadOnly]
  public List<Enemy> enemies = new List<Enemy>();

  public override void Update() {
    base.Update();
    // damage all enemies in my trigger
    foreach (var enemy in enemies) {
      enemy.Damage(stats.damagePerSecond * Time.deltaTime);
    }
  }

  // on contact with an enemy, add i
  void OnTriggerEnter2D(Collider2D other) {
    if (other.CompareTag("Enemy")) {
      var enemy = other.GetComponent<Enemy>();
      if (enemy != null) {
        enemies.Add(enemy);
      }
    }
  }

  void OnTriggerExit2D(Collider2D other) {
    if (other.CompareTag("Enemy")) {
      var enemy = other.GetComponent<Enemy>();
      if (enemy != null) {
        enemies.Remove(enemy);
      }
    }
  }
}
