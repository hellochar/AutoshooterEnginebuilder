using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using Unity.VisualScripting;
using UnityEngine;

public class SpellMonoBehaviour : MonoBehaviour {
  public Stats scalar;

  public float timeCreated;
  public float timeAlive => Time.time - timeCreated;
  // oh fuck, this doesn't work if the owning game object dies (e.g. a totem despawns)
  public SpellInstance instance;
  public Stats stats => instance.stats.ScaleIgnoreZeros(scalar);

  private bool initialized = false;

  public virtual void Initialize(SpellInstance instance) {
    initialized = true;
    this.instance = instance;
    timeCreated = Time.time;
    if (stats.size > 0) {
      transform.localScale = new Vector3(stats.size, stats.size, 1);
    }
  }

  void Start() {
    // cannot use instance == null because instance may have been assigned but then Destroyed() since
    if (!initialized) {
      throw new Exception("Initialize was not called on " + this);
    }
  }

  public virtual void Update() {
    if (stats.duration > 0 && timeAlive > stats.duration) {
      Destroy(gameObject);
    }
  }
}
