using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour {
  public float damage;
  public float lifetime = 2.0f;
  public float timeCreated;

  internal void Initialize(Stats stats) {
    this.damage = stats.damage;
    this.lifetime = stats.duration;
    // set velocity based on facing direction
    var rb = GetComponent<Rigidbody2D>();
    rb.velocity = new Vector2(Mathf.Cos(transform.eulerAngles.z * Mathf.Deg2Rad), Mathf.Sin(transform.eulerAngles.z * Mathf.Deg2Rad)) * stats.speed;

    // scale size
    if (stats.size > 0) {
      transform.localScale = new Vector3(stats.size, stats.size, 1);
    }
  }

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
}
