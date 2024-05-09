using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour {
  public GameObject enemy;
  public GameObject itemOnGround;
  public float timeStarted;
  public GameObject player;
  public float elapsed => Time.time - timeStarted;
  public List<Spell> spells;
  public List<SpellModifier> modifiers;
  public LevelDescription levelDescription;

  void Start() {
    timeStarted = Time.time;
    player = GameObject.Find("Avatar");
    SpawnItemsOnGround(10);
    SpawnModifiersOnGround(10);
    StartSpawnSchedule();
  }

  private void SpawnModifiersOnGround(int num) {
    var modifierPool = new List<SpellModifier>(modifiers);
    for (int i = 0; i < num; i++) {
      if (modifierPool.Count == 0) {
        break;
      }
      var modifier = modifiers[Random.Range(0, modifiers.Count)];
      // modifierPool.Remove(modifier);

      var item = Instantiate(itemOnGround, Random.insideUnitCircle * 50, Quaternion.identity);
      item.GetComponent<AvatarPickup>().modifier = modifier;
    }
  }

  private void SpawnItemsOnGround(int num) {
    var spellPool = new List<Spell>(spells);
    for (int i = 0; i < num; i++) {
      if (spellPool.Count == 0) {
        break;
      }
      var spell = spellPool[Random.Range(0, spellPool.Count)];
      // spellPool.Remove(spell);

      var item = Instantiate(itemOnGround, Random.insideUnitCircle * 50, Quaternion.identity);
      item.GetComponent<AvatarPickup>().spell = spell;
    }
  }

  public void StartSpawnSchedule() {
    // start a coroutine for each spawn rule
    foreach (var rule in levelDescription.spawnSchedule) {
      StartCoroutine(rule.SpawnCoroutine(player));
    }
  }
}
