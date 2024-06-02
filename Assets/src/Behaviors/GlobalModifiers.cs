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

  [CheatGUIProperty]
  public float EnemyHP = 1;
  [CheatGUIProperty]
  public float EnemySpeed = 1;
  [CheatGUIProperty]
  public float EnemySize = 1;
  [CheatGUIProperty]
  public float EnemyDamage = 1;
  [CheatGUIProperty]
  public float EnemySpawnRate = 1;
  [CheatGUIProperty]
  public float XPMult = 1;
  [CheatGUIProperty]
  public float SpawnScheduleMult = 1;

  // player
  public float PlayerSpeed = 3.0f;
  public float PlayerSize = 1.0f;


  [ConsoleMethod("MS", "Modify stats")]
  public static void ModifyStats(string name, float multiplier) {
    instance.statsMultiplier = instance.statsMultiplier.With(name, multiplier);
    Debug.Log(instance.statsMultiplier);
  }

  [ConsoleMethod("SetEnemyHPMultiplier", "Set the enemy HP multiplier")]
  public static void SetEnemyHPMultiplier(float multiplier) {
    instance.EnemyHP = multiplier;
  }

  [ConsoleMethod("SetEnemySpeedMultiplier", "Set enemy speed multiplier")]
  public static void SetEnemySpeedMultiplier(float multiplier) {
    instance.EnemySpeed = multiplier;
  }

  [ConsoleMethod("SetEnemySizeMultiplier", "Set enemy size multiplier")]
  public static void SetEnemySizeMultiplier(float multiplier) {
    instance.EnemySize = multiplier;
  }

  [ConsoleMethod("SetEnemyDamageMultiplier", "Set enemy damage multiplier")]
  public static void SetEnemyDamageMultiplier(float multiplier) {
    instance.EnemyDamage = multiplier;
  }

  [ConsoleMethod("SetEnemySpawnRateMultiplier", "Set enemy spawn rate multiplier")]
  public static void SetEnemySpawnRateMultiplier(float multiplier) {
    instance.EnemySpawnRate = multiplier;
  }

  [ConsoleMethod("SetXPMultiplier", "Set XP multiplier")]
  public static void SetXPMultiplier(float multiplier) {
    instance.XPMult = multiplier;
  }

  public static void SetSpawnScheduleMultiplier(float multiplier) {
    instance.SpawnScheduleMult = multiplier;
  }

  void Awake() {
    instance = this;

    string initial = JsonUtility.ToJson(ToDict());
    string savedInitial = PlayerPrefs.GetString("gm-initial", "{}");
    Debug.Log("initial: " + initial + ", savedInitial: " + savedInitial);

    if (initial == savedInitial) {
      // we're still using the same initial values as was last saved
      string modified = PlayerPrefs.GetString("gm-modified", "{}");
      var dict = JsonUtility.FromJson<Dictionary<string, float>>(modified);
      LoadFromDict(dict);
    } else {
      PlayerPrefs.SetString("gm-initial", initial);
      Save();
    }
  }

  public Dictionary<string, float> ToDict() {
    return new Dictionary<string, float> {
      { "EnemyHP", EnemyHP },
      { "EnemySpeed", EnemySpeed },
      { "EnemySize", EnemySize },
      { "EnemyDamage", EnemyDamage },
      { "EnemySpawnRate", EnemySpawnRate },
      { "XPMult", XPMult },
      { "SpawnScheduleMult", SpawnScheduleMult },
      { "PlayerSpeed", PlayerSpeed },
      { "PlayerSize", PlayerSize },
    };
  }

  public void LoadFromDict(Dictionary<string, float> dict) {
    EnemyHP = dict["EnemyHP"];
    EnemySpeed = dict["EnemySpeed"];
    EnemySize = dict["EnemySize"];
    EnemyDamage = dict["EnemyDamage"];
    EnemySpawnRate = dict["EnemySpawnRate"];
    XPMult = dict["XPMult"];
    SpawnScheduleMult = dict["SpawnScheduleMult"];
    PlayerSpeed = dict["PlayerSpeed"];
    PlayerSize = dict["PlayerSize"];
  }

  public void Save() {
    string json = JsonUtility.ToJson(ToDict());
    Debug.Log("saving: " + json);
    PlayerPrefs.SetString("gm-modified", json);
    PlayerPrefs.Save();
  }
}
