using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class CameraController : MonoBehaviour {
  public static CameraController instance;
  public GameObject target;
  [ReadOnly(true)]
  public Vector2 initialOffset;
  [NonSerialized]
  public new Camera camera;

  public float lerpSpeed = 1f;
  public float moveTowardsSpeed = 1f;
  public GameObject scroll;

  // update initialOffset in editor on change
  public void OnValidate() {
    if (target != null) {
      initialOffset = transform.position - target.transform.position;
    }
  }

  void Awake() {
    instance = this;
  }

  void Start() {
    // todo replace with cinemachine
    camera = GetComponent<Camera>();
  }

  void Update() {
    if (target != null) {
      // lerp towards target
      Vector2 targetXY =
        scroll.activeInHierarchy ?
        target.transform.position.xy() + initialOffset :
        target.transform.position;

      Vector3 targetPosition = targetXY.z(transform.position.z);

      transform.position = Vector3.Lerp(transform.position, targetPosition, lerpSpeed * Time.deltaTime);
      transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveTowardsSpeed * Time.deltaTime);
      // transform.position = target.transform.position + initialOffset;
    }
  }
}
