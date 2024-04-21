using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerListener : MonoBehaviour {
  public event System.Action<Enemy> onHit;
  void OnTriggerEnter2D(Collider2D other) {
    if (other.CompareTag("Enemy")) {
      var enemy = other.GetComponent<Enemy>();
      if (enemy) {
        onHit?.Invoke(enemy);
      }
    }
  }
}
