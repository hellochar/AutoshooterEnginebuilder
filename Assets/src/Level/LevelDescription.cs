using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class LevelDescription : ScriptableObject {
  public List<Spell> spells;
  public List<SpellModifier> modifiers;
  [SerializeReference, SubclassSelector]
  public TerrainDescription terrain;
  public List<SpawnRule> spawnSchedule;
}

[System.Serializable]
public class TerrainDescription {
  public int width;
  public int height;
  public bool filled;
  public int numRooms;
  public int minRoomSize;
  public int maxRoomSize;
  public int numRewards;
  public int numCoins;
  public int numGems;
  public int numGrassPatches;
  public int grassPatchSize;
}
