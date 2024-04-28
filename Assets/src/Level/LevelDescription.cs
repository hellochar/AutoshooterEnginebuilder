using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class LevelDescription : ScriptableObject {
  public List<SpawnRule> spawnSchedule;
  // TODO procgen parameters
}
