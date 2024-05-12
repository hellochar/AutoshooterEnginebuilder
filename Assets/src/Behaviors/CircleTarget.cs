using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleTarget : SpellMonoBehaviour {
  public GameObject target;
  public float distance = 2;
  public float angle = 0;
  public float timePerRotation = 5;
  public bool matchRotation = true;
  void Start() {
    if (target == null) {
      target = PlayerController.instance.gameObject;
    }
    if (angle == 0) {
      // extract from existing rotation
      angle = transform.rotation.eulerAngles.z * Mathf.Deg2Rad;
    }
    UpdatePosition();
  }

  // Update is called once per frame
  void Update() {
    angle += 2 * Mathf.PI * Time.deltaTime / timePerRotation;
    UpdatePosition();
  }

  public void UpdatePosition() {
    transform.position = target.transform.position + new Vector3(
      distance * Mathf.Cos(angle),
      distance * Mathf.Sin(angle),
      0
    );
    if (matchRotation) {
      transform.rotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
    }
  }

}
