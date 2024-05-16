using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

[CreateAssetMenu]
public class SpellModifier : ScriptableObject, IComparable<SpellModifier> {
  public int priority = 0;
  public Stats statAdd;
  public Stats statScale = Stats.one;
  [ShowAssetPreview]
  public Sprite icon;

  internal Stats ModifyStats(Stats stats) {
    return stats.Add(statAdd).ScaleIgnoreZeros(statScale);
  }

  public virtual SpellCast ModifyCast(SpellCast Cast) {
    return Cast;
  }

  public virtual void ModifyGameObject(SpellInstance instance, GameObject go) {
  }

  public int CompareTo(SpellModifier other) {
    return priority.CompareTo(other.priority);
  }

  internal void Merge(SpellModifier reward) {
    statAdd = statAdd.Add(reward.statAdd);
    statScale = statScale.ScaleIgnoreZeros(reward.statScale);
  }

  public string Description {
    get {
      // format stats like "+1 amount, +1 cooldown"
      var addDescription = statAdd.Describe((key, value) => $"+{value} {key}", ", ", 0);
      var scaleDescription = statScale.Describe((key, value) => {
        var percentDifference = (value - 1) * 100;
        var sign = percentDifference > 0 ? "+" : "";
        return $"{sign}{percentDifference:0}% {key}";
      },
      ", ",
      1);
      return $"{addDescription}\n{scaleDescription}".Trim();
    }
  }
}

[Serializable]
public class SpellModifierList {
  // private SortedList<int, SpellModifier> modifiers = new SortedList<int, SpellModifier>();
  private List<SpellModifier> modifiers = new ();

  public void Add(SpellModifier modifier) {
    // modifiers.Add(modifier.priority, modifier);
    modifiers.Add(modifier);
    modifiers.Sort();
  }

  public void Remove(SpellModifier modifier) {
    // modifiers.Values.Remove(modifier);
    modifiers.Remove(modifier);
  }

  public Stats ModifyStats(Stats stats) {
    Stats final = stats.Clone();
    foreach (var modifier in modifiers) {
      final = modifier.ModifyStats(final);
    }
    return final;
  }

  public SpellCast ModifyCast(SpellCast Cast) {
    foreach (var modifier in modifiers) {
      Cast = modifier.ModifyCast(Cast);
    }
    return Cast;
  }

  public IList<SpellModifier> Values() {
    return modifiers;
  }

  internal void ModifyGameObject(SpellInstance instance, GameObject go) {
    foreach (var modifier in modifiers) {
      modifier.ModifyGameObject(instance, go);
    }
  }
}
