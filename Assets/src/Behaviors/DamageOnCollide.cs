using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class DamageOnCollide : SpellMonoBehaviour {

  HashSet<Enemy> damagedEnemies = new ();

  void OnTriggerEnter2D(Collider2D other) {
    var enemy = other.GetComponent<Enemy>();
    if (enemy != null && !damagedEnemies.Contains(enemy)) {
      enemy.Damage(stats.damage);
      damagedEnemies.Add(enemy);
      StartCoroutine(RemoveEnemy(enemy));
    }
  }

  private IEnumerator RemoveEnemy(Enemy enemy) {
    yield return new WaitForSeconds(0.5f);
    damagedEnemies.Remove(enemy);
  }
}
