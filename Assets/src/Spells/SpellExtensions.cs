using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class SpellExtensions {
  public static GameObject[] Enemies() {
    return GameObject.FindGameObjectsWithTag("Enemy");
  }

  public static GameObject RandomEnemy() {
    var enemies = Enemies();
    if (enemies.Length == 0) {
      return null;
    }
    var randomEnemyIndex = Random.Range(0, enemies.Length);
    var randomEnemy = enemies[randomEnemyIndex];
    return randomEnemy;
  }

  public static IEnumerable<GameObject> NearestEnemies(Vector3 position) {
    var enemies = Enemies();
    return enemies.OrderBy(enemy => Vector3.Distance(position, enemy.transform.position));
  }
}
