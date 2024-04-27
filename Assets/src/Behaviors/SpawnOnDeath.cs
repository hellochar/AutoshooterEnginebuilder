using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class SpawnOnDeath : SpellMonoBehaviour {
  public GameObject prefab;

  void OnDestroy() {
    instance.SpellInstantiate(prefab, transform.position, Quaternion.identity);
  }
}
