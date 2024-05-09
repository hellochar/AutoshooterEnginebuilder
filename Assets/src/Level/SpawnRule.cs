using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

[System.Serializable]
public class SpawnRule {
  // seconds when this rule is active
  [MinMaxSlider(0, 60 * 30)]
  public Vector2 timeframe;

  public float timeBetweenSpawns;
  public List<WeightedPrefab> spawnList;

  public IEnumerator SpawnCoroutine(GameObject avatar) {
    yield return new WaitForSeconds(timeframe.x);
    var duration = timeframe.y - timeframe.x;
    var startTime = Time.time;
    while (Time.time - startTime < duration) {
      var draw = WeightedPrefab.WeightedDraw(spawnList);

      // spawn outside the camera
      Vector2 offset = Random.insideUnitCircle.normalized * 12;
      Vector3 position = new Vector3(offset.x, offset.y, 0);
      UnityEngine.Object.Instantiate(draw.prefab, avatar.transform.position + position, Quaternion.identity);

      var multipliedTimeBetweenSpawns = timeBetweenSpawns / GlobalModifiers.instance.enemySpawnRateMultiplier;
      yield return new WaitForSeconds(multipliedTimeBetweenSpawns);
    }
  }
}
