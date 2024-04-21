using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FrostNova : Effect {
  public GameObject prefab;
  public float cooldown = 6.0f;
  // public float damage = 6;
  public float speed = 12;
  public float size = 5.0f;
  public float debuffDuration = 2.0f;

  void Start() {
    StartCoroutine(Routine());
  }

  IEnumerator Routine() {
    while (true) {
      yield return new WaitForSeconds(cooldown);
      var frostNova = Instantiate(prefab, transform.position, Quaternion.identity);
      frostNova.transform.localScale = new Vector3(size, size, 1);
      frostNova.GetComponent<TriggerListener>().onHit += HandleHit;
    }
  }

  private void HandleHit(Enemy enemy) {
    enemy.Freeze(debuffDuration);
  }
}
