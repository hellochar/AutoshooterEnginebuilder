using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : SpellMonoBehaviour {
  void Start() {
    var rb = GetComponent<Rigidbody2D>();
    // set velocity based on facing direction
    rb.velocity = new Vector2(Mathf.Cos(transform.eulerAngles.z * Mathf.Deg2Rad), Mathf.Sin(transform.eulerAngles.z * Mathf.Deg2Rad)) * stats.speed;
  }

  // on contact with an enemy, damage it
  void OnTriggerEnter2D(Collider2D other) {
    if (other.TryGetComponent<Enemy>(out var enemy)) {
      enemy.Damage(stats.damage);
      Destroy(gameObject);
    }
  }
}
