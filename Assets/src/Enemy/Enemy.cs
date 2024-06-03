using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : MonoBehaviour {
  public static HashSet<Enemy> all = new ();
  public float speed = 1.0f;
  public float damage = 1.0f;
  public float HP = 10;
  public int XPGain = 5;
  public bool boss = false;
  public GameObject damageDink;
  public GameObject blood;
  public GameObject XPDrop;
  public List<WeightedPrefab> dropTable = new ();

  void Start() {
    var globalModifiers = GlobalModifiers.instance;
    speed *= globalModifiers.EnemySpeed;
    HP *= globalModifiers.EnemyHP;
    damage *= globalModifiers.EnemyDamage;
    transform.localScale *= globalModifiers.EnemySize;
    all.Add(this);
  }

  void OnDestroy() {
    all.Remove(this);
  }

  void LateUpdate() {
    bool destroy = false;
    if (HP <= 0) {
      OnDeath();
      destroy = true;
    }

    if (!boss && !IsRelevant()) {
      transform.position = Level.activeLevel.FindSpawnPosition();
      // Debug.Log("Destroying enemy from irrelevance " + this, this);
      // destroy = true;
    }

    if (destroy) {
      Destroy(gameObject);
    }
  }

  private void OnDeath() {
    // add to player score
    var player = PlayerController.instance;
    if (blood != null) {
      Instantiate(blood, transform.position, Quaternion.Euler(0, 0, Random.Range(0, 360)), transform.parent);
    }

    // player.GainXP(XPGain);
    player.Score += 1;

    // experiment - don't drop coins
    // var entry = WeightedPrefab.WeightedDraw(dropTable);
    // if (entry.prefab != null) {
    //   Instantiate(entry.prefab, transform.position, Quaternion.identity);
    // }

    if (XPDrop != null) {
      var xpDrop = Instantiate(XPDrop, transform.position, Quaternion.identity, transform.parent);
      xpDrop.GetComponent<AvatarPickup>().XP = XPGain;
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

  // detect if the enemy is too far away from the player as to not
  // be relevant, and Destroy if so
  public bool IsRelevant() {
    var player = PlayerController.instance;
    var offset = transform.position - player.transform.position;
    var distance2 = offset.sqrMagnitude;
    var threshold = 20;
    return distance2 < threshold * threshold;
    // var camera = CameraController.instance.camera;
    // Vector3 viewPos = camera.WorldToViewportPoint(transform.position);

    // const float buffer = 0.1f;
    // return viewPos.x >= -buffer && viewPos.x <= 1 + buffer && viewPos.y >= -buffer && viewPos.y <= 1 + buffer;
  }

  internal void Freeze(float debuffDuration) {
    this.AddComponent<Frozen>().duration = debuffDuration;
  }
}
