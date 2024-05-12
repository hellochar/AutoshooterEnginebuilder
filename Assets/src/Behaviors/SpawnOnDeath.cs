using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class SpawnOnDeath : SpellMonoBehaviour {
  public GameObject prefab;

  void OnDestroy() {
    if(!gameObject.scene.isLoaded) {
      return;
    }

    instance.SpellInstantiate(prefab, transform.position, Quaternion.identity);
  }
}
