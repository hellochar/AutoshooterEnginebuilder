using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

public class SpawnOnDeath : MonoBehaviour {
  public GameObject prefab;

  void OnDestroy() {
    Instantiate(prefab, transform.position, Quaternion.identity);
  }
}
