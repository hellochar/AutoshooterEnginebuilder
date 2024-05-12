using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour {
  public static HashSet<Enemy> all = new ();
  public float speed = 1.0f;
  public float damage = 1.0f;
  public float HP = 10;
  public int XPGain = 5;
  public GameObject damageDink;
  public GameObject blood;
  public List<WeightedPrefab> dropTable = new ();

  void Start() {
    var globalModifiers = GlobalModifiers.instance;
    speed *= globalModifiers.enemySpeedMultiplier;
    HP *= globalModifiers.enemyHPMultiplier;
    damage *= globalModifiers.enemyDamageMultiplier;
    transform.localScale *= globalModifiers.enemySizeMultiplier;
    all.Add(this);
  }

  void OnDestroy() {
    all.Remove(this);
  }

  void LateUpdate() {
    if (HP <= 0) {
      OnDeath();
      Destroy(gameObject);
    }
  }

  private void OnDeath() {
    // add to player score
    var player = PlayerController.instance;
    if (blood != null) {
      Instantiate(blood, transform.position, Quaternion.Euler(0, 0, Random.Range(0, 360)));
    }

    player.XP += XPGain;
    player.Score += 1;

    var entry = WeightedPrefab.WeightedDraw(dropTable);
    if (entry.prefab != null) {
      Instantiate(entry.prefab, transform.position, Quaternion.identity);
    }
  }

  // if we collide with the player, damage them
  void OnCollisionEnter2D(Collision2D collision) {
    if (collision.gameObject.name == "Avatar") {
      var player = collision.gameObject.GetComponent<PlayerController>();
      player.Damage(this);
    }
  }

  public void Damage(float damage) {
    HP -= damage;
    // add damage dink
    if (damageDink != null) {
      Instantiate(damageDink, transform.position, Quaternion.Euler(0, 0, Random.Range(0, 360)));
    }
  }

  internal void Freeze(float debuffDuration) {
    this.AddComponent<Frozen>().duration = debuffDuration;
  }
}
