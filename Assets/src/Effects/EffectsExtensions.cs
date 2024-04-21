using System.Linq;
using UnityEngine;

public static class EffectsExtensions {
  public static GameObject[] Enemies(this Effect _) {
    return GameObject.FindGameObjectsWithTag("Enemy");
  }

  public static GameObject RandomEnemy(this Effect _) {
    var enemies = _.Enemies();
    if (enemies.Length == 0) {
      return null;
    }
    var randomEnemyIndex = Random.Range(0, enemies.Length);
    var randomEnemy = enemies[randomEnemyIndex];
    return randomEnemy;
  }

  public static GameObject NearestEnemy(this Effect _, Vector3 position) {
    var enemies = _.Enemies();
    if (enemies.Length == 0) {
      return null;
    }
    var nearestEnemy = enemies.OrderBy(enemy => Vector3.Distance(position, enemy.transform.position)).First();
    return nearestEnemy;
  }


  public static GameObject ShootProjectile(this Effect _, GameObject prefab, Vector3 position, Vector3 target, float speed) {
    return _.ShootProjectile(prefab, position, Mathf.Atan2(target.y - position.y, target.x - position.x) * Mathf.Rad2Deg, speed);
  }

  public static GameObject ShootProjectile(this Effect _, GameObject prefab, Vector3 position, float degrees, float speed) {
    var instance = Object.Instantiate(prefab, position, Quaternion.Euler(new Vector3(0, 0, degrees)));
    instance.GetComponent<Rigidbody2D>().velocity = new Vector2(Mathf.Cos(degrees * Mathf.Deg2Rad), Mathf.Sin(degrees * Mathf.Deg2Rad)) * speed;
    return instance;
  }
}
