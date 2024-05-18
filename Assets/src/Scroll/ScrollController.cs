using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ScrollController : MonoBehaviour {
  [FormerlySerializedAs("spellIconPrefab")]
  public GameObject entityPrefab;
  public GameObject page;
  public Scroll scroll;
  public GameObject[] gridSlots;
  public static ScrollController instance;

  void Awake() {
    instance = this;
  }

  GameObject GridSlotFor(Vector2Int pos) {
    return gridSlots[pos.y * scroll.grid.width + pos.x];
  }

  void Start() {
    // fill gridslots from transform children
    gridSlots = new GameObject[page.transform.childCount];
    for (int i = 0; i < page.transform.childCount; i++) {
      gridSlots[i] = page.transform.GetChild(i).gameObject;
    }
    if (gridSlots.Length != scroll.grid.width * scroll.grid.height) {
      Debug.LogError("Grid slots count does not match grid size: " + gridSlots.Length + " != " + scroll.grid.width * scroll.grid.height);
    }

    foreach (var entity in scroll.grid.Entities) {
      CreateIcon(entity);
    }
    scroll.grid.OnAdded += (entity) => {
      CreateIcon(entity);
    };
    scroll.grid.OnRemoved += (entity) => {
      RemoveIcon(entity);
    };
  }

  void CreateIcon(Entity entity) {
    var gridSlot = GridSlotFor(entity.position);
    var entityGO = Instantiate(entityPrefab, gridSlot.transform);
    entityGO.GetComponent<EntityController>().Initialize(entity);
  }

  void RemoveIcon(Entity entity) {
    var gridSlot = GridSlotFor(entity.position);
    Destroy(gridSlot.transform.GetChild(0).gameObject);
  }

  public void Toggle() {
    gameObject.SetActive(!gameObject.activeSelf);
  }
}
