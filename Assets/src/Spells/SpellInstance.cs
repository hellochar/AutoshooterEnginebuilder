using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ISpellContext {
  SpellModifierList Modifiers { get; }
}

// Holds runtime state for a Spell
public class SpellInstance : MonoBehaviour {
  public Spell spell;
  public ISpellContext context;
  public Stats baseStats => spell.stats;
  public Stats stats => context.Modifiers.ModifyStats(baseStats);

  public Dictionary<string, GameObject> variables = new Dictionary<string, GameObject>();

  internal SpellInstance Configure(ISpellContext context, Spell spell) {
    this.context = context;
    this.spell = spell;
    return this;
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
        SpellCast Cast = context.Modifiers.ModifyCast(spell.effect.Cast);
        Cast.Invoke(this);
      //   yield return new WaitForSeconds(0.1f);
      // }
    }
  }

  void OnDestroy() {
    foreach (var variable in variables.Values) {
      Destroy(variable);
    }
    spell.effect.End(this);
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
