using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class SpellExtensions {
  public static GameObject[] Enemies() {
    return GameObject.FindGameObjectsWithTag("Enemy");
  }

  public static GameObject RandomEnemy(Vector3 position, float range = 11) {
    var enemies = Enemies().Where(enemy => Vector3.Distance(enemy.transform.position, position) <= range).ToArray();
    if (enemies.Length == 0) {
      return null;
    }
    var randomEnemyIndex = Random.Range(0, enemies.Length);
    var randomEnemy = enemies[randomEnemyIndex];
    return randomEnemy;
  }

  public static IEnumerable<GameObject> NearestEnemies(Vector3 position, float range = 11) {
    return Enemies()
      .OrderBy(enemy => Vector3.Distance(position, enemy.transform.position))
      .TakeWhile(enemy => Vector3.Distance(position, enemy.transform.position) <= range);
  }
}
