using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using Unity.Mathematics;
using UnityEngine;

public class Homing : SpellMonoBehaviour {
  public float recomputeTime = 0.5f;
  public Quaternion desiredRotation;
  public float turnSpeed = 360;
  public bool random = false;

  void Start() {
    StartCoroutine(Routine());
    desiredRotation = transform.rotation;
  }

  void Update() {
    // rotate towards it over time
    transform.rotation = Quaternion.RotateTowards(transform.rotation, desiredRotation, turnSpeed * Time.deltaTime);
  }

  private IEnumerator Routine() {
    while (true) {
      yield return new WaitForSeconds(recomputeTime);
      if (random) {
        // randomly vary the rotation by turnSpeed
        desiredRotation = Quaternion.Euler(0, 0, transform.rotation.eulerAngles.z + UnityEngine.Random.Range(-turnSpeed / 2, turnSpeed / 2));
        // desiredRotation = Quaternion.Euler(0, 0, UnityEngine.Random.Range(0, 360));
      } else {
        var nearestEnemy = SpellExtensions.NearestEnemies(transform.position).FirstOrDefault();
        if (nearestEnemy != null) {
          // point myself at it
          var offset = nearestEnemy.transform.position - transform.position;
          var angle = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg;
          desiredRotation = Quaternion.Euler(0, 0, angle);
          // transform.rotation = Quaternion.Euler(0, 0, angle);
        }
      }
    }
  }
}
