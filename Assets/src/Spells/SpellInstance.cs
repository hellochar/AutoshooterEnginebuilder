using UnityEngine;

public class SpellInstance : MonoBehaviour {
  public Spell spell;
  public Stats stats => spell.stats;

  void Start() {
    StartCoroutine(spell.Routine(this));
  }
}
