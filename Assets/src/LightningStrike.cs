using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightningStrike : MonoBehaviour {
  public GameObject sfx;
  public float damage = 25;
  public float cooldown = 2.7f;
  void Start() {
    StartCoroutine(LightningStrikeRoutine());
  }

  IEnumerator LightningStrikeRoutine() {
    while (true) {
      yield return new WaitForSeconds(cooldown);
      var enemies = GameObject.FindGameObjectsWithTag("Enemy");
      if (enemies.Length == 0) {
        continue;
      }
      var randomEnemyIndex = Random.Range(0, enemies.Length);
      var randomEnemy = enemies[randomEnemyIndex];

      // create a lightning SFX at the enemy's position
      var lightning = Instantiate(sfx, randomEnemy.transform.position, Quaternion.identity);
      randomEnemy.GetComponent<Enemy>().Damage(damage);
    }
  }

  // Update is called once per frame
  void Update() {

  }
}
