using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class SpawnOnTrigger : SpellMonoBehaviour {
  public GameObject prefab;

  void SpellTrigger() {
    instance.SpellInstantiate(prefab, transform.position, Quaternion.identity);
  }
}
