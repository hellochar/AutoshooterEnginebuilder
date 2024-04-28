using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class WeightedPrefab {
  public float weight;
  public GameObject prefab;

  public static WeightedPrefab WeightedDraw(List<WeightedPrefab> list) {
    var totalWeight = list.Sum(entry => entry.weight);
    var random = UnityEngine.Random.Range(0, totalWeight);
    var currentWeight = 0.0f;
    foreach (var entry in list) {
      currentWeight += entry.weight;
      if (random <= currentWeight) {
        return entry;
      }
    }
    return null;
  }
}
