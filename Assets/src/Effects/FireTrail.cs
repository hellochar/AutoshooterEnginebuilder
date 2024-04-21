using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FireTrail : Effect {
  public GameObject prefab;
  public float distancePerCast = 0.4f;
  public float damagePerSecond = 6;
  public float size = 0.4f;
  public float duration = 2.0f;

  void Start() {
    StartCoroutine(Routine());
  }

  // leave a trail of fire clouds
  IEnumerator Routine() {
    var lastPos = transform.position;
    while (true) {
      var pos = transform.position;
      if ((pos - lastPos).magnitude > distancePerCast) {
        lastPos = pos;
        // yield return new WaitForSeconds(interval);
        var cloud = Instantiate(prefab, transform.position, Quaternion.identity);
        cloud.GetComponent<DamageField>().Initialize(damagePerSecond, duration, size);
      }
      yield return new WaitForEndOfFrame();
    }
  }
}
