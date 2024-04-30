using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircleTarget : SpellMonoBehaviour {
  public GameObject target;
  public float distance = 2;
  public float angle = 0;
  public float timePerRotation = 5;
  void Start() {
    if (target == null) {
      target = GameObject.Find("Avatar");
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
  }

}
