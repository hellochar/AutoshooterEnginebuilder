using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// TODO merge with SFX
public class EffectAnimation : MonoBehaviour {
  void Start() {
    // play any animation
    // find first named animation
    var animator = GetComponent<Animator>();
    animator.Play(animator.runtimeAnimatorController.animationClips[0].name);

    // destroy when animation is done
    Destroy(gameObject, animator.runtimeAnimatorController.animationClips[0].length);
  }
}
