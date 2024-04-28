using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class MoveRandomly : MonoBehaviour {
  Enemy enemy;
  Rigidbody2D rb;
  public float directedAngle = 0;
  public float randomAnglePerSecond = 90;
  void Start() {
    enemy = GetComponent<Enemy>();
    rb = GetComponent<Rigidbody2D>();
    directedAngle = Random.Range(0, 360);
  }

  void Update() {
    // move directedAngle by adding randomAnglePerSecond and using perlin noise as the random value
    directedAngle += randomAnglePerSecond * Time.deltaTime * (2 * Mathf.PerlinNoise(Time.time, 0) - 1);

    // move with physics
    var direction = new Vector3(Mathf.Cos(directedAngle * Mathf.Deg2Rad), Mathf.Sin(directedAngle * Mathf.Deg2Rad));
    var velocity = direction * enemy.speed;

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
