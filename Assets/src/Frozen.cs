using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

// TODO status/debuff system
public class Frozen : MonoBehaviour {
  public float duration = 2.0f;
  public RigidbodyConstraints2D originalConstraints;
  private Color originalColor;

  private SpriteRenderer sr;

  void Start() {
    Destroy(this, duration);
    // prevent movement

    // var enemy = GetComponent<Enemy>();
    // enemy.speed = 0;

    // TODO uhh, this kinda sucks
    this.originalConstraints = GetComponent<Rigidbody2D>().constraints;
    GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;

    // make sprite look cold
    sr = GetComponentInChildren<SpriteRenderer>();
    this.originalColor = sr.color;
    sr.color = Color.blue;
  }

  void OnDestroy() {
    GetComponent<Rigidbody2D>().constraints = originalConstraints;
    sr.color = originalColor;
  }
}
