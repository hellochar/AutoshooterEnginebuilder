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

  public IEnumerator SpawnCoroutine() {
    while (true) {
      yield return null;
      var multiplier = GlobalModifiers.instance.spawnScheduleMultiplier;
      bool shouldSpawn = Time.time > timeframe.x * multiplier && Time.time < timeframe.y * multiplier;
      if (shouldSpawn) {
        var selectedPrefab = WeightedPrefab.WeightedDraw(spawnList);

        var position = FindSpawnPosition();
        UnityEngine.Object.Instantiate(selectedPrefab.prefab, position, Quaternion.identity, Level.activeLevel.transform);

        var multipliedTimeBetweenSpawns = timeBetweenSpawns / GlobalModifiers.instance.enemySpawnRateMultiplier;
        yield return new WaitForSeconds(multipliedTimeBetweenSpawns);
      }
    }
  }

  public IEnumerator SpawnCoroutineNotAccountingForMultiplier() {
    yield return new WaitForSeconds(timeframe.x);
    var duration = timeframe.y - timeframe.x;
    var startTime = Time.time;
    while (Time.time - startTime < duration) {
      var selectedPrefab = WeightedPrefab.WeightedDraw(spawnList);

      var position = FindSpawnPosition();
      UnityEngine.Object.Instantiate(selectedPrefab.prefab, position, Quaternion.identity, Level.activeLevel.transform);

      var multipliedTimeBetweenSpawns = timeBetweenSpawns / GlobalModifiers.instance.enemySpawnRateMultiplier;
      yield return new WaitForSeconds(multipliedTimeBetweenSpawns);
    }
  }

  Vector2 FindSpawnPosition() {
    Rect bounds = Level.activeLevel.GetBoundsInner();
    Vector2 playerPosition = PlayerController.instance.transform.position;

    for (int guard = 0; guard < 15; guard++) {
      // spawn outside the camera
      Vector2 offset = Random.insideUnitCircle.normalized * 8;
      Vector2 position = playerPosition + offset;

      // we may spawn inside the level collider, but it doesn't matter because
      // physics should push it immediately

      // don't spawn if outside level bounds
      if (bounds.Contains(position)) {
        return position;
      }
    }

    return playerPosition + Random.insideUnitCircle.normalized * 8;
  }
}
