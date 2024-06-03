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
      var multiplier = GlobalModifiers.instance.SpawnScheduleMult;
      bool shouldSpawn = Time.time > timeframe.x * multiplier && Time.time < timeframe.y * multiplier;
      if (shouldSpawn) {
        var selectedPrefab = WeightedPrefab.WeightedDraw(spawnList);

        var position = Level.activeLevel.FindSpawnPosition();
        UnityEngine.Object.Instantiate(selectedPrefab.prefab, position, Quaternion.identity, Level.activeLevel.transform);

        var multipliedTimeBetweenSpawns = timeBetweenSpawns / GlobalModifiers.instance.EnemySpawnRate;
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

      var position = Level.activeLevel.FindSpawnPosition();
      UnityEngine.Object.Instantiate(selectedPrefab.prefab, position, Quaternion.identity, Level.activeLevel.transform);

      var multipliedTimeBetweenSpawns = timeBetweenSpawns / GlobalModifiers.instance.EnemySpawnRate;
      yield return new WaitForSeconds(multipliedTimeBetweenSpawns);
    }
  }
}
