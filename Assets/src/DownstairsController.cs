using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// when the avatar goes downstairs, go to the next level
public class DownstairsController : MonoBehaviour {
  void OnTriggerEnter2D(Collider2D other) {
    if (other.gameObject == PlayerController.instance.gameObject) {
      PlayerController.instance.ShowModifierRewards();
      Level.activeLevel.NextLevel();
    }
  }
}
