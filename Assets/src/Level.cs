using System.Collections;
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

  private SpellModifier MakeStatMultModifier(string name, Stats stats) {
    var modifier = ScriptableObject.CreateInstance<SpellModifier>();
    modifier.name = name;
    modifier.statScale = stats;
    return modifier;
  }
  private SpellModifier MakeStatAddModifier(string name, Stats stats) {
    var modifier = ScriptableObject.CreateInstance<SpellModifier>();
    modifier.name = name;
    modifier.statAdd = stats;
    return modifier;
  }


  void InitializeModifiers() {
    modifiers = new List<SpellModifier>() {
      MakeStatMultModifier("+20% damage", new Stats() { damage = 1.2f }),
      MakeStatMultModifier("-20% cooldown", new Stats() { cooldown = 0.8f }),
      MakeStatMultModifier("+50% size", new Stats() { size = 1.5f }),
      MakeStatMultModifier("+50% speed", new Stats() { speed = 1.5f }),
      MakeStatAddModifier("+1 amount", new Stats() { amount = 1 }),
    };

    // // for each stat field, create a modifier
    // var fields = typeof(Stats).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
    // foreach (var field in fields) {
    //   // var modifier = new SpellModifier() {
    //   //   name = $"+1 {field.Name}",
    //   // };
    //   // modifier.statAdd = new Stats();
    //   // field.SetValue(modifier.statAdd, 1);

    //   var modifier = ScriptableObject.CreateInstance<SpellModifier>();
    //   modifier.name = $"20% {field.Name}";

    //   object statScale = modifier.statScale;
    //   field.SetValue(statScale, 1.2f);
    //   modifier.statScale = (Stats)statScale;

    //   modifiers.Add(modifier);
    // }
  }

  void Start() {
    InitializeModifiers();
    timeStarted = Time.time;
    player = GameObject.Find("Avatar");
    // spawn 5 enemies
    for (int i = 0; i < 5; i++) {
      SpawnEnemy(Random.insideUnitCircle.normalized * 5);
    }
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

    // spawn 10 different modifiers
    for (int i = 0; i < 10; i++) {
      var modifier = modifiers[Random.Range(0, modifiers.Count)];
      var item = Instantiate(itemOnGround, Random.insideUnitCircle * 25, Quaternion.identity);
      item.GetComponent<AvatarPickup>().modifier = modifier;
    }
    StartCoroutine(EnemySpawner());
  }

  Enemy SpawnEnemy(Vector2 offset) {
    var position = new Vector3(offset.x, offset.y, 0);
    var enemyInstance = Instantiate(enemy, position + player.transform.position, Quaternion.identity);
    return enemyInstance.GetComponent<Enemy>();
  }

  public IEnumerator EnemySpawner() {
    while (true) {
      float timeBetweenSpawns = Mathf.Clamp(Utils.MapLinear(elapsed, 0, 120, 1, 0.25f), 0.1f, 1);
      yield return new WaitForSeconds(timeBetweenSpawns);
      var enemy = SpawnEnemy(Random.insideUnitCircle.normalized * 5);

      enemy.speed = Utils.MapLinear(elapsed, 0, 120, 1, 3);
    }
  }
}
