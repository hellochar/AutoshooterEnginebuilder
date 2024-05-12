using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MeleeWeapon : SpellMonoBehaviour {
  public float baseSpriteRotation = 0;
  public float restingDistance = 0.5f;
  float desiredRotation;
  Vector3 desiredOffset;
  private GameObject target;
  private Coroutine attackCoroutine;

  void Start() {
    desiredRotation = transform.rotation.eulerAngles.z;
    desiredOffset = transform.position;
    StartCoroutine(Routine());
  }

  private IEnumerator Routine() {
    while (true) {
      if (attackCoroutine != null) {
        // skip this frame
        yield return new WaitForEndOfFrame();
      }

      target = SpellExtensions.NearestEnemies(instance.transform.position).FirstOrDefault()?.gameObject;
      if (target != null) {
        var offset = target.transform.position - instance.transform.position;

        // point at nearest target
        desiredRotation = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg - baseSpriteRotation;
        // stays 0.5 in front of the player
        desiredOffset = offset.normalized * restingDistance;
      }
      yield return new WaitForEndOfFrame();
    }
  }

  public void Attack() {
    if (target == null) return;

    // var direction = nearestTarget.transform.position - instance.transform.position;
    // var targetInRange = direction.magnitude < instance.stats.range;
    // if (targetInRange) {
    attackCoroutine = StartCoroutine(AttackRoutine(target));
    // }
  }

  public IEnumerator AttackRoutine(GameObject target) {
    // travel towards target for half the cooldown
    var startTime = Time.time;
    while (Time.time - startTime < instance.stats.cooldown / 2) {
      // target died, finish the attack
      if (target == null) {
        break;
      }
      var actualOffset = target.transform.position - instance.transform.position;
      // if we're very close to actual offset, we're done
      if (actualOffset.magnitude < 0.2f) {
        break;
      }
      var offset = target.transform.position - instance.transform.position;
      desiredRotation = Mathf.Atan2(offset.y, offset.x) * Mathf.Rad2Deg - baseSpriteRotation;
      desiredOffset = offset.normalized * instance.stats.range;
      yield return new WaitForEndOfFrame();
    }
    // second half will return to resting position
    attackCoroutine = null;
  }

  void Update() {
    var lerpSpeed = instance.stats.speed;
    transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0, 0, desiredRotation), Time.deltaTime * lerpSpeed);
    transform.position = Vector3.Lerp(transform.position, instance.transform.position + desiredOffset, Time.deltaTime * lerpSpeed);
  }
}
