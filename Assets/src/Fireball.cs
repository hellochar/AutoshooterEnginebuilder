using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Fireball : MonoBehaviour {
  public GameObject projectile;
  // Start is called before the first frame update
  void Start() {
    StartCoroutine(FireballRoutine());
  }
// every second, fire a Fireball projectile at the nearest enemy

  IEnumerator FireballRoutine() {
    while (true) {
      yield return new WaitForSeconds(1.0f);
      var enemies = GameObject.FindGameObjectsWithTag("Enemy");
      if (enemies.Length == 0) {
        continue;
      }
      var nearestEnemy = enemies.OrderBy(enemy => Vector3.Distance(transform.position, enemy.transform.position)).First();
      var direction = nearestEnemy.transform.position - transform.position;

      var fireball = Instantiate(projectile, transform.position, Quaternion.identity);
      // rotate to face the enemy
      var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
      fireball.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
      fireball.GetComponent<Rigidbody2D>().velocity = direction.normalized * 5;
    }
  }
}
