using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class DestroyedOnCollide : SpellMonoBehaviour {
  bool shouldDestroy = false;
  void LateUpdate() {
    if (shouldDestroy) {
      Destroy(gameObject);
    }
  }
  void OnTriggerEnter2D(Collider2D other) {
    var enemy = other.GetComponent<Enemy>();
    if (enemy != null) {
      shouldDestroy = true;
    }
  }
}
