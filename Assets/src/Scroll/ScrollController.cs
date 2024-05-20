using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ScrollController : MonoBehaviour {
  public GameObject page;
  public Scroll scroll;
  [NaughtyAttributes.ReadOnly]
  public GridSlot[] gridSlots;
  public static ScrollController instance;

  void OnValidate() {
    // fill gridslots from transform children
    gridSlots = new GridSlot[page.transform.childCount];
    for (int i = 0; i < page.transform.childCount; i++) {
      gridSlots[i] = page.transform.GetChild(i).GetComponent<GridSlot>();
    }
    if (gridSlots.Length != Scroll.WIDTH * Scroll.HEIGHT) {
      Debug.LogError("Grid slots count does not match grid size: " + gridSlots.Length + " != " + scroll.grid.width * scroll.grid.height);
    }
  }

  void Awake() {
    instance = this;
  }

  GridSlot GridSlotFor(Vector2Int pos) {
    return gridSlots[pos.y * scroll.grid.width + pos.x];
  }

  void Start() {
    foreach (var entity in scroll.grid.Entities) {
      CreateEntityController(entity);
    }
    scroll.grid.OnAdded += (entity) => {
      CreateEntityController(entity);
    };
    scroll.grid.OnRemoved += (entity) => {
      HandleEntityRemoved(entity);
    };
  }

  void CreateEntityController(Entity entity) {
    GridSlotFor(entity.position).HandleEntityAdded(entity);
  }

  void HandleEntityRemoved(Entity entity) {
    GridSlotFor(entity.position).HandleEntityRemoved(entity);
  }

  public void Toggle() {
    gameObject.SetActive(!gameObject.activeSelf);
  }
}
