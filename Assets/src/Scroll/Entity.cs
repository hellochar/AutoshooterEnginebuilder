using System;
using UnityEngine;

[System.Serializable]
public class Entity {
  public Vector2Int position;
  public int level = 1;
  [NonSerialized]
  Grid grid;
  public Spell spell;
  public SpellModifier modifier;

  public Sprite Icon => spell?.icon ?? modifier?.icon;
  public string Name => spell?.name ?? modifier?.name;

  internal void ApplyReward(SpellModifier reward) {
    level += 1;
    if (modifier == null) {
      modifier = ScriptableObject.CreateInstance<SpellModifier>();
    }
    modifier.Merge(reward);
  }
}
