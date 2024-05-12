using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

using static SpellExtensions;

public interface ISpellContext {
  SpellModifierList Modifiers { get; }
}

public class EmptyContext : ISpellContext {
  public static EmptyContext Instance = new EmptyContext();
  public SpellModifierList Modifiers => new SpellModifierList();
  private EmptyContext() { }
}

// Holds runtime state for a Spell
public class SpellInstance : MonoBehaviour {
  public Spell spell;
  public ISpellContext context;
  // private StatsCache baseStatsCache = new StatsCache((Stats spellStats, Stats globalModifier) => {
  //   return spellStats.ScaleIgnoreZeros(globalModifier);
  // });
  // public Stats baseStats => baseStatsCache.Get(spell.stats, GlobalModifiers.instance.statsMultiplier);
  public Stats baseStats => spell.stats.ScaleIgnoreZeros(GlobalModifiers.instance.statsMultiplier);
  public Stats stats => context.Modifiers.ModifyStats(baseStats);

  public Dictionary<string, object> variables = new Dictionary<string, object>();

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
        var player = PlayerController.instance;
        if (player.TryCast(this)) {
          SpellCast Cast = context.Modifiers.ModifyCast(spell.effect.Cast);
          Cast.Invoke(this);
        }
      //   yield return new WaitForSeconds(0.1f);
      // }
    }
  }

  void OnDestroy() {
    foreach (object variable in variables.Values) {
      if (variable is GameObject go) {
        Destroy(go);
      }
    }
    spell.effect.End(this);
  }

  public GameObject SpellInstantiate(GameObject prefab, Vector3 position, Quaternion rotation) {
    GameObject go = Instantiate(prefab, position, rotation);
    context.Modifiers.ModifyGameObject(this, go);
    // get all spellmonobehaviours and initialize them
    foreach (var spellMonoBehaviour in go.GetComponentsInChildren<SpellMonoBehaviour>()) {
      spellMonoBehaviour.Initialize(this);
    }
    return go;
  }

  public IEnumerable<Vector3> GetTargets(ETargetSelector selector, Vector3 position, int amount) {
    switch (selector) {
      case ETargetSelector.NearestEnemy:
        return NearestEnemies(position, stats.range)
          .Take(amount)
          .Select(e => e.transform.position);
      case ETargetSelector.RandomEnemy:
        return Enumerable.Range(0, amount)
          .Select(_ => RandomEnemy(position, stats.range))
          .NotNull()
          .Select(e => e.transform.position);
      case ETargetSelector.EvenAngles:
        var randomOffset = UnityEngine.Random.Range(0, 360);
        return Enumerable.Range(0, amount)
          .Select(i => 360 / amount * i + randomOffset)
          .Select(angle => new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * stats.range)
          .Select(v => position + new Vector3(v.x, v.y, 0));
      case ETargetSelector.RandomOnRangeEdge:
        return Enumerable.Range(0, amount)
          .Select(_ => UnityEngine.Random.insideUnitCircle.normalized * stats.range)
          .Select(v => position + new Vector3(v.x, v.y, 0));
      default:
      case ETargetSelector.RandomInRange:
        return Enumerable.Range(0, amount)
          .Select(_ => UnityEngine.Random.insideUnitCircle * stats.range)
          .Select(v => position + new Vector3(v.x, v.y, 0));
    }
  }

}
