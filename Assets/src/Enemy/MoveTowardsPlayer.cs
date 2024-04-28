using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class MoveTowardsPlayer : MonoBehaviour {
  GameObject player;
  Enemy enemy;
  Rigidbody2D rb;

  void Start() {
    player = GameObject.Find("Avatar");
    enemy = GetComponent<Enemy>();
    rb = GetComponent<Rigidbody2D>();
  }

  void Update() {
    var offset = player.transform.position - transform.position;
    var direction = offset.normalized;
    var velocity = direction * enemy.speed;

    // move with physics
    // TODO make player not have intertia
    // GetComponent<Rigidbody2D>().velocity = velocity;

    // respect rigidbody constraints
    if (rb.constraints.HasFlag(RigidbodyConstraints2D.FreezePositionX)) {
      velocity.x = 0;
    }
    if (rb.constraints.HasFlag(RigidbodyConstraints2D.FreezePositionY)) {
      velocity.y = 0;
    }

    transform.position += velocity * Time.deltaTime;
  }
}
