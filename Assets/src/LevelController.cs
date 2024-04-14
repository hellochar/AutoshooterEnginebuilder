using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelController : MonoBehaviour {
  public GameObject enemy;
  public float timeStarted;
  public GameObject player;

  void Start() {
    timeStarted = Time.time;
    player = GameObject.Find("Avatar");
    // spawn 5 enemies
    for (int i = 0; i < 5; i++) {
      var pos = UnityEngine.Random.insideUnitCircle.normalized * 5;
      var position = new Vector3(pos.x, pos.y, 0);
      var enemyInstance = Instantiate(enemy, position + player.transform.position, Quaternion.identity);
    }
    StartCoroutine(EnemySpawner());
  }

  public IEnumerator EnemySpawner() {
    while (true) {
      yield return new WaitForSeconds(1);
      var pos = UnityEngine.Random.insideUnitCircle.normalized * 5;
      var position = new Vector3(pos.x, pos.y, 0);
      var enemyInstance = Instantiate(enemy, position + player.transform.position, Quaternion.identity);
    }
  }
}
