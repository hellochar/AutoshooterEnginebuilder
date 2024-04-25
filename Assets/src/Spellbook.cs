using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Spellbook : MonoBehaviour {
  public List<Spell> Spells = new List<Spell>();
  public event System.Action<Spell> OnSpellAdded;
  public event System.Action<Spell> OnSpellRemoved;

  void Start() {
    foreach (var spell in Spells) {
      this.AddComponent<SpellInstance>().spell = spell;
    }
  }

  public void Add(Spell spell) {
    Spells.Add(spell);
    this.AddComponent<SpellInstance>().spell = spell;
    OnSpellAdded?.Invoke(spell);
  }

  public void Remove(Spell spell) {
    Spells.Remove(spell);
    OnSpellRemoved?.Invoke(spell);
  }
}
