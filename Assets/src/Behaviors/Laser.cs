using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class Laser : SpellMonoBehaviour {
  public override void Initialize(SpellInstance instance) {
    base.Initialize(instance);
    // sets x scale to range, y to size
    transform.localScale = new Vector3(stats.range, stats.size, 1);
  }

  void Start() {
    transform.localScale = new Vector3(stats.range, stats.size, 1);
  }

  void Update() {
    // transform.position = instance.transform.position;
  }
}
