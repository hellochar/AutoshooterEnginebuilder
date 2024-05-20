using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ErrorMessageController : MonoBehaviour, IPointerClickHandler {
  public TMPro.TMP_Text errorMessageText;
  Animator animator;

  void Awake() {
    animator = GetComponent<Animator>();
    gameObject.SetActive(false);
  }

  public void OnPointerClick(PointerEventData eventData) {
    // go to last frame of animation
    animator.Play("ErrorPop", 0, 1);
  }

  public void ShowMessage(string message) {
    gameObject.SetActive(true);
    errorMessageText.text = message;
    animator.Play("ErrorPop", 0, 0);
  }

  void Update() {
    if (!animator.GetCurrentAnimatorStateInfo(0).IsName("ErrorPop")) {
      // Animation has ended
      gameObject.SetActive(false);
    }
  }
}
