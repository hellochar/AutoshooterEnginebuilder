using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour {
  public GameObject enemy;
  public float timeStarted;
  public GameObject player;
  public float elapsed => Time.time - timeStarted;

  void Start() {
    timeStarted = Time.time;
    player = GameObject.Find("Avatar");
    // spawn 5 enemies
    for (int i = 0; i < 5; i++) {
      SpawnEnemy(Random.insideUnitCircle.normalized * 5);
    }
    StartCoroutine(EnemySpawner());
  }

  Enemy SpawnEnemy(Vector2 offset) {
    var position = new Vector3(offset.x, offset.y, 0);
    var enemyInstance = Instantiate(enemy, position + player.transform.position, Quaternion.identity);
    return enemyInstance.GetComponent<Enemy>();
  }

  public IEnumerator EnemySpawner() {
    while (true) {
      float timeBetweenSpawns = Mathf.Clamp(Utils.MapLinear(elapsed, 0, 120, 1, 0.25f), 0.1f, 1);
      yield return new WaitForSeconds(timeBetweenSpawns);
      var enemy = SpawnEnemy(Random.insideUnitCircle.normalized * 5);

      enemy.speed = Utils.MapLinear(elapsed, 0, 120, 1, 3);
    }
  }
}
