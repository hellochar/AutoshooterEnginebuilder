using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour {
  public float damage;
  public float lifetime = 2.0f;
  public float timeCreated;
  void Start() {
    timeCreated = Time.time;
  }

  void Update() {
    if (Time.time - timeCreated > lifetime) {
      Destroy(gameObject);
    }
  }

  // on contact with an enemy, damage it
  void OnTriggerEnter2D(Collider2D other) {
    if (other.CompareTag("Enemy")) {
      var enemy = other.GetComponent<Enemy>();
      enemy.Damage(damage);
      Destroy(gameObject);
    }
  }

  internal void Initialize(Stats stats) {
    this.damage = stats.damage;
    this.lifetime = stats.duration;
  }
}
