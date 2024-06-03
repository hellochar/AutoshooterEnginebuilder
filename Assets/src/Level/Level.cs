using System;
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
  public int Depth = 1;

  public void SetDepth(int depth) {
    this.Depth = depth;
    description = description.ModifyByDepth(depth);
  }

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
    level.SetDepth(Depth + 1);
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

  public Vector2 FindSpawnPosition() {
    if (description.terrain.filled) {
      return FindSpawnPositionInTerrain();
    } else {
      return FindSpawnPositionAnywhere();
    }
  }

  Vector2 FindSpawnPositionInTerrain() {
    // idk why this doesn't work
    // Vector2 position = FindSpawnPositionAnywhere();
    // Collider2D levelCollider = Level.activeLevel.generator.tilemapObject.GetComponent<CompositeCollider2D>();
    // return levelCollider.ClosestPoint(position);
    Vector2 position = FindSpawnPositionAnywhere();
    for (int i = 0; i < 20; i++) {
      var tile = generator.tilemap.GetTile(generator.tilemap.WorldToCell(position));
      var wall = generator.wall;
      if (tile != wall) {
        return position;
      }
      position = FindSpawnPositionAnywhere();
    }
    return position;
  }

  Vector2 FindSpawnPositionAnywhere() {
    Rect bounds = activeLevel.GetBoundsInner();
    Vector2 playerPosition = PlayerController.instance.transform.position;

    for (int guard = 0; guard < 15; guard++) {
      // spawn outside the camera
      Vector2 offset = UnityEngine.Random.insideUnitCircle.normalized * 8;
      Vector2 position = playerPosition + offset;

      // we may spawn inside the level collider, but it doesn't matter because
      // physics should push it immediately

      // don't spawn if outside level bounds
      if (bounds.Contains(position)) {
        return position;
      }
    }

    return playerPosition + UnityEngine.Random.insideUnitCircle.normalized * 8;
  }
}
