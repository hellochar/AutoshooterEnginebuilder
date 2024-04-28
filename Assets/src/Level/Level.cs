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
    SpawnItemsOnGround();
    SpawnModifiersOnGround();
    StartSpawnSchedule();
  }

  private void SpawnModifiersOnGround() {
    // spawn 5 different modifiers
    for (int i = 0; i < 3; i++) {
      var modifier = modifiers[Random.Range(0, modifiers.Count)];
      var item = Instantiate(itemOnGround, Random.insideUnitCircle * 25, Quaternion.identity);
      item.GetComponent<AvatarPickup>().modifier = modifier;
    }
  }

  private void SpawnItemsOnGround() {
    // spawn items on ground
    // pick 3 random spells
    var spellPool = new List<Spell>(spells);
    for (int i = 0; i < 3; i++) {
      if (spellPool.Count == 0) {
        break;
      }
      var spell = spellPool[Random.Range(0, spellPool.Count)];
      spellPool.Remove(spell);
      var item = Instantiate(itemOnGround, Random.insideUnitCircle.normalized * 12, Quaternion.identity);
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
