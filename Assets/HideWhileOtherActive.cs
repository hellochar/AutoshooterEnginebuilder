using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HideWhileOtherActive : MonoBehaviour {
  public GameObject other;
  private Image spriteRenderer;
  void Start() {
    spriteRenderer = GetComponent<Image>();
  }

  void Update() {
    if (other.activeSelf) {
      spriteRenderer.enabled = false;
    } else {
      spriteRenderer.enabled = true;
    }
  }
}
