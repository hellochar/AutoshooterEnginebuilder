using System;
using UnityEngine;

[System.Serializable]
public class Entity {
  public Vector2Int position;
  public int level = 1;
  [NonSerialized]
  public Grid grid;
  public bool InGrid => grid != null;
  public Spell spell;
  public SpellModifier modifier;
  public Cluster cluster => grid?.FindCluster(position);

  public Sprite Icon => spell?.icon ?? modifier?.icon;
  public string Name => spell?.name ?? modifier?.name;

  internal void ApplyMergeReward(SpellModifier reward) {
    level += 1;
    if (modifier == null) {
      modifier = ScriptableObject.CreateInstance<SpellModifier>();
    }
    modifier.Merge(reward);
  }
}
