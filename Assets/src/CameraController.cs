using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class CameraController : MonoBehaviour {
  public GameObject target;
  [ReadOnly(true)]
  public Vector3 initialOffset;

  public float lerpSpeed = 1f;
  public float moveTowardsSpeed = 1f;

  // update initialOffset in editor on change
  public void OnValidate() {
    if (target != null) {
      initialOffset = transform.position - target.transform.position;
    }
  }

  void Start() {
    // todo replace with cinemachine
  }

  void Update() {
    if (target != null) {
      // lerp towards target
      var targetPosition = target.transform.position + initialOffset;
      transform.position = Vector3.Lerp(transform.position, targetPosition, lerpSpeed * Time.deltaTime);
      transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveTowardsSpeed * Time.deltaTime);
      // transform.position = target.transform.position + initialOffset;
    }
  }
}
