using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PoisonCloud : Effect {
  public GameObject prefab;
  public float cooldown = 6.0f;
  public float range = 5.0f;
  public float duration = 3.0f;
  public float damagePerSecond = 20.0f;
  public float size = 1.4f;

  // Start is called before the first frame update
  void Start() {
    StartCoroutine(Routine());
  }
// every second, fire a Fireball projectile at the nearest enemy

  IEnumerator Routine() {
    while (true) {
      yield return new WaitForSeconds(cooldown);
      var nearbyPosition = UnityEngine.Random.insideUnitCircle * range;
      var cloud = Instantiate(prefab, transform.position + new Vector3(nearbyPosition.x, nearbyPosition.y, 0), Quaternion.identity);
      cloud.GetComponent<DamageField>().Initialize(damagePerSecond, duration, size);
    }
  }
}
