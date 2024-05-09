using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour {
  public float speed = 1.0f;
  public float damage = 1.0f;
  public float HP = 10;
  public int XPGain = 5;
  public List<WeightedPrefab> dropTable = new ();

  void Start() {
    var globalModifiers = GlobalModifiers.instance;
    speed *= globalModifiers.enemySpeedMultiplier;
    HP *= globalModifiers.enemyHPMultiplier;
    damage *= globalModifiers.enemyDamageMultiplier;
    transform.localScale *= globalModifiers.enemySizeMultiplier;
  }

  void LateUpdate() {
    if (HP <= 0) {
      OnDeath();
      Destroy(gameObject);
    }
  }

  private void OnDeath() {
    // add to player score
    var player = GameObject.Find("Avatar").GetComponent<PlayerController>();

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
  }

  internal void Freeze(float debuffDuration) {
    this.AddComponent<Frozen>().duration = debuffDuration;
  }
}
