using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class TriggerOnCollide : SpellMonoBehaviour {
  void OnTriggerEnter2D(Collider2D other) {
    var enemy = other.GetComponent<Enemy>();
    if (enemy != null) {
      SendMessage("SpellTrigger", this, SendMessageOptions.DontRequireReceiver);
    }
  }
}
