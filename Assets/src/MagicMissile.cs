using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MagicMissile : MonoBehaviour {
  public GameObject projectile;
  public float damage = 6;
  public float cooldown = 0.4f;
  public float speed = 12;
  void Start() {
    StartCoroutine(MagicMissileRoutine());
  }

  IEnumerator MagicMissileRoutine() {
    while (true) {
      yield return new WaitForSeconds(cooldown);
      var enemies = GameObject.FindGameObjectsWithTag("Enemy");
      if (enemies.Length == 0) {
        continue;
      }
      var nearestEnemy = enemies.OrderBy(enemy => Vector3.Distance(transform.position, enemy.transform.position)).First();
      var direction = nearestEnemy.transform.position - transform.position;
      var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

      var missile = Instantiate(projectile, transform.position, Quaternion.FromToRotation(Vector3.right, direction));
      missile.GetComponent<Projectile>().damage = damage;
      missile.GetComponent<Rigidbody2D>().velocity = direction.normalized * speed;
    }
  }

  // Update is called once per frame
  void Update() {

  }
}
