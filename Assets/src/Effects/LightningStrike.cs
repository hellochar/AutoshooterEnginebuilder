using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightningStrike : Effect {
  public GameObject sfx;
  public float damage = 25;
  public float cooldown = 2.7f;
  void Start() {
    StartCoroutine(LightningStrikeRoutine());
  }

  IEnumerator LightningStrikeRoutine() {
    while (true) {
      yield return new WaitForSeconds(cooldown);
      var randomEnemy = this.RandomEnemy();
      if (randomEnemy != null) {
        // create a lightning SFX at the enemy's position
        var lightning = Instantiate(sfx, randomEnemy.transform.position, Quaternion.identity);
        randomEnemy.GetComponent<Enemy>().Damage(damage);
      }
    }
  }
}
