using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour {
  public float speed = 1.0f;
  public float damage = 1.0f;
  public float HP = 10;

  void Start() {

  }

  void Update() {
    // move towards the player
    var player = GameObject.Find("Avatar");

    var offset = player.transform.position - transform.position;
    var direction = offset.normalized;
    var velocity = direction * speed;

    // move with physics
    // TODO make player not have intertia
    // GetComponent<Rigidbody2D>().velocity = velocity;

    // respect rigidbody constraints
    if (GetComponent<Rigidbody2D>().constraints.HasFlag(RigidbodyConstraints2D.FreezePositionX)) {
      velocity.x = 0;
    }
    if (GetComponent<Rigidbody2D>().constraints.HasFlag(RigidbodyConstraints2D.FreezePositionY)) {
      velocity.y = 0;
    }

    transform.position += velocity * Time.deltaTime;
  }

  void LateUpdate() {
    if (HP <= 0) {
      Destroy(gameObject);
      // add to player score
      var player = GameObject.Find("Avatar").GetComponent<PlayerController>();
      player.Score += 1;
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
