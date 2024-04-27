using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class DamageField : MonoBehaviour {
  public float damagePerSecond;
  public float lifetime = 2.0f;
  public float timeCreated;

  internal void Initialize(Stats stats) {
    this.damagePerSecond = stats.damagePerSecond;
    this.lifetime = stats.duration;
    transform.localScale = new Vector3(stats.size, stats.size, 1);
  }

  [ReadOnly]
  public List<Enemy> enemies = new List<Enemy>();

  void Start() {
    timeCreated = Time.time;
  }

  void Update() {
    if (Time.time - timeCreated > lifetime) {
      Destroy(gameObject);
    }

    // damage all enemies in my trigger
    foreach (var enemy in enemies) {
      enemy.Damage(damagePerSecond * Time.deltaTime);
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
