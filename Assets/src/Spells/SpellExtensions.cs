using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class SpellExtensions {
  public static Enemy RandomEnemy(Vector3 position, float range = 11) {
    return Enemy.all.Where(enemy => Vector3.Distance(position, enemy.transform.position) <= range).PickRandom();
  }

  public static IEnumerable<Enemy> NearestEnemies(Vector3 position, float range = 11) {
    return Enemy.all
      .OrderBy(enemy => Vector3.Distance(position, enemy.transform.position))
      .TakeWhile(enemy => Vector3.Distance(position, enemy.transform.position) <= range);
  }
}
