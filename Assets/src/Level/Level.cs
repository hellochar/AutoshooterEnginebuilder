using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour {
  public GameObject levelPrefab;
  public LevelGenerator generator;
  public GameObject enemy;
  public float timeStarted;
  public float elapsed => Time.time - timeStarted;
  public LevelDescription description;
  public static Level activeLevel;

  void OnEnable() {
    activeLevel = this;
  }

  void OnDisable() {
    if (activeLevel == this) {
      activeLevel = null;
    }
  }

  void Start() {
    timeStarted = Time.time;
    StartSpawnSchedule();
  }

  public void NextLevel() {
    var levelGO = Instantiate(levelPrefab);
    var level = levelGO.GetComponent<Level>();
    // remove this level
    Destroy(gameObject);
  }

  public void StartSpawnSchedule() {
    // start a coroutine for each spawn rule
    foreach (var rule in description.spawnSchedule) {
      StartCoroutine(rule.SpawnCoroutine());
    }
  }

  public Rect GetBoundsOuter() {
    return new Rect(0, 0, description.terrain.width, description.terrain.height);
  }

  public Rect GetBoundsInner() {
    return new Rect(1, 1, description.terrain.width - 2, description.terrain.height - 2);
  }
}
