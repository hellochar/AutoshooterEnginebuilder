using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour {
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

    transform.position += velocity * Time.deltaTime;

  }

  // if we collide with the player, damage them
  void OnCollisionEnter2D(Collision2D collision) {
    if (collision.gameObject.name == "Avatar") {
      var player = collision.gameObject.GetComponent<PlayerController>();
      player.Damage(this);
    }
  }
}
