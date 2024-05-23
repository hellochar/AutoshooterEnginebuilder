using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using IngameDebugConsole;
using NaughtyAttributes;
using UnityEngine;

public class GlobalModifiers : MonoBehaviour {
  public static GlobalModifiers instance;
  public Stats statsMultiplier;

  public float enemyHPMultiplier = 1;
  public float enemySpeedMultiplier = 1;
  public float enemySizeMultiplier = 1;
  public float enemyDamageMultiplier = 1;
  public float enemySpawnRateMultiplier = 1;
  public float XPMultiplier = 1;
  public float spawnScheduleMultiplier = 1;

  void Awake() {
    instance = this;
  }

  [ConsoleMethod("MS", "Modify stats")]
  public static void ModifyStats(string name, float multiplier) {
    instance.statsMultiplier = instance.statsMultiplier.With(name, multiplier);
    Debug.Log(instance.statsMultiplier);
  }

  [ConsoleMethod("SetEnemyHPMultiplier", "Set the enemy HP multiplier")]
  public static void SetEnemyHPMultiplier(float multiplier) {
    instance.enemyHPMultiplier = multiplier;
  }

  [ConsoleMethod("SetEnemySpeedMultiplier", "Set enemy speed multiplier")]
  public static void SetEnemySpeedMultiplier(float multiplier) {
    instance.enemySpeedMultiplier = multiplier;
  }

  [ConsoleMethod("SetEnemySizeMultiplier", "Set enemy size multiplier")]
  public static void SetEnemySizeMultiplier(float multiplier) {
    instance.enemySizeMultiplier = multiplier;
  }

  [ConsoleMethod("SetEnemyDamageMultiplier", "Set enemy damage multiplier")]
  public static void SetEnemyDamageMultiplier(float multiplier) {
    instance.enemyDamageMultiplier = multiplier;
  }

  [ConsoleMethod("SetEnemySpawnRateMultiplier", "Set enemy spawn rate multiplier")]
  public static void SetEnemySpawnRateMultiplier(float multiplier) {
    instance.enemySpawnRateMultiplier = multiplier;
  }

  [ConsoleMethod("SetXPMultiplier", "Set XP multiplier")]
  public static void SetXPMultiplier(float multiplier) {
    instance.XPMultiplier = multiplier;
  }

  public static void SetSpawnScheduleMultiplier(float multiplier) {
    instance.spawnScheduleMultiplier = multiplier;
  }
}
