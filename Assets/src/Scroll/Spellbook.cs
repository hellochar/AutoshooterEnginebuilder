using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Spellbook : MonoBehaviour, ISpellContext {
  // TODO turn this into a List<Component> initialComponents
  // TODO keep a Grid internally
  // TODO component class = Spell | Modifier
  // TODO make this adding a component
  // TODO UI that handles drag and drop
  public List<Spell> Spells = new List<Spell>();
  public event System.Action<Spell> OnSpellAdded;
  public event System.Action<Spell> OnSpellRemoved;

  public SpellModifierList Modifiers = new ();
  SpellModifierList ISpellContext.Modifiers => Modifiers;

  public event System.Action<SpellModifier> OnModifierAdded;
  public event System.Action<SpellModifier> OnModifierRemoved;

  void Start() {
    // Modifiers.AddModifier(new SpellModifier { statAdd = new Stats { cooldown = -1 } });
    foreach (var spell in Spells) {
      // this.AddComponent<SpellInstance>().Configure(this, spell);
    }
  }

  public void Add(Spell spell) {
    Spells.Add(spell);
    // this.AddComponent<SpellInstance>().Configure(this, spell);
    OnSpellAdded?.Invoke(spell);
  }

  public void Remove(Spell spell) {
    Spells.Remove(spell);
    OnSpellRemoved?.Invoke(spell);
  }

  public void AddModifier(SpellModifier modifier) {
    Modifiers.Add(modifier);
    OnModifierAdded?.Invoke(modifier);
  }

  public void RemoveModifier(SpellModifier modifier) {
    Modifiers.Remove(modifier);
    OnModifierRemoved?.Invoke(modifier);
  }
}
