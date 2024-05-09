using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class TargetBounce : SpellMonoBehaviour {
  public LineRenderer lineRenderer;
  public GameObject target;

  void Start() {
    Update();
  }

  void Update() {
    if (target != null) {
      lineRenderer.SetPosition(0, transform.position);
      lineRenderer.SetPosition(1, target.transform.position);
    }
  }
}
