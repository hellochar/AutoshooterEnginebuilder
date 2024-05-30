using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : SpellMonoBehaviour {
  private Rigidbody2D rb;
  void Start() {
    rb = GetComponent<Rigidbody2D>();
    Update();
  }

  public override void Update() {
    base.Update();
    // set velocity based on facing direction
    rb.velocity = new Vector2(Mathf.Cos(transform.eulerAngles.z * Mathf.Deg2Rad), Mathf.Sin(transform.eulerAngles.z * Mathf.Deg2Rad)) * stats.speed;
  }
}
