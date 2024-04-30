using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Holds runtime state for a Spell
public class SpellInstance : MonoBehaviour {
  public Spell spell;
  public Spellbook? spellbook;
  public Stats baseStats => spell.stats;
  public Stats stats => spellbook?.Modifiers.ModifyStats(baseStats) ?? baseStats;

  public Dictionary<string, GameObject> variables = new Dictionary<string, GameObject>();

  internal void Configure(Spellbook spellbook, Spell spell) {
    this.spellbook = spellbook;
    this.spell = spell;
  }

  void Start() {
    StartCoroutine(Routine());
  }

  public IEnumerator Routine() {
    spell.effect.Begin(this);
    while (true) {
      if (stats.cooldown > 0) {
        yield return new WaitForSeconds(stats.cooldown);
      } else {
        yield return new WaitForEndOfFrame();
      }

      // for (int i = 0; i < stats.amount + 1; i++) {
        SpellCast Cast = spellbook?.Modifiers.ModifyCast(spell.effect.Cast) ?? spell.effect.Cast;
        Cast.Invoke(this);
      //   yield return new WaitForSeconds(0.1f);
      // }
    }
  }

  public GameObject SpellInstantiate(GameObject prefab, Vector3 position, Quaternion rotation) {
    GameObject go = Instantiate(prefab, position, rotation);
    // get all spellmonobehaviours and initialize them
    foreach (var spellMonoBehaviour in go.GetComponentsInChildren<SpellMonoBehaviour>()) {
      spellMonoBehaviour.Initialize(this);
    }
    return go;
  }
}
