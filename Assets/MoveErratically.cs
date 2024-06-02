using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Projectile))]
public class MoveErratically : MonoBehaviour {
  Projectile projectile;
  Homing homing;
  float baseHomingTurnSpeed;
  public float period = 1;
  public float timeToZero = 0.5f;
  public float scalar = 4;
  void Start() {
    projectile = GetComponent<Projectile>();
    homing = GetComponent<Homing>();
    if (homing != null) {
      baseHomingTurnSpeed = homing.turnSpeed;
    }
  }

  void Update() {
    var value = Eval(projectile.timeAlive) * scalar;
    if (value == 0) {
      // lol
      value = 0.00001f;
    }
    projectile.scalar.speed = value;
    if (homing != null) {
      homing.turnSpeed = baseHomingTurnSpeed * value;
    }
  }

  // by default integral(e^(-x)) from 0 to 1 is -1/e + 1 ~= 0.632
  private static float EXP_NORMALIZER = 1f / 0.63212055f;
  float Eval(float time) {
    float timeNorm = time / period % 1;
    // we're using exp(-x) as our base fn, linearly scaled to 0 at timeToZero

    var zeroValue = Mathf.Exp(-timeToZero);

    return Mathf.Clamp(Mathf.Exp(-timeNorm) - zeroValue, 0, 1) * EXP_NORMALIZER;
  }
}
