using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class LevelDescription : ScriptableObject {
  public List<Spell> spells;
  public List<SpellModifier> modifiers;
  [SerializeReference, SubclassSelector]
  public TerrainDescription terrain;
  public List<SpawnRule> spawnSchedule;

  internal LevelDescription ModifyByDepth(int depth1) {
    LevelDescription newDescription = Instantiate(this);
    int depth0 = depth1 - 1;
    // increase width and height by 4
    // increase numRooms by 1 every other depth
    newDescription.terrain.width += 4 * depth0;
    newDescription.terrain.height += 4 * depth0;

    var numNewRooms = depth0 / 2;
    newDescription.terrain.numRooms += numNewRooms;

    var numNewGrassPatches = depth0 / 3;
    newDescription.terrain.numGrassPatches += numNewGrassPatches;
    newDescription.terrain.grassPatchSize += depth0;

    return newDescription;
  }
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
