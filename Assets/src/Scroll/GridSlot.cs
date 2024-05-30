using System;
using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.EventSystems;

public class GridSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler {
  public GameObject entityPrefab;

  [ReadOnly]
  public Vector2Int pos;
  [ReadOnly]
  public ScrollController scrollController;
  public Scroll scroll => scrollController.scroll;
  void OnValidate() {
    var index = transform.GetSiblingIndex();
    scrollController = GetComponentInParent<ScrollController>();
    pos = new Vector2Int(index % Scroll.WIDTH, index / Scroll.WIDTH);
  }

  void Awake() {
    // destroy design-time entity icons
    foreach (Transform child in transform) {
      Destroy(child.gameObject);
    }
  }

  public void OnDrop(PointerEventData eventData) {
    Debug.Log("OnDrop: " + eventData);
    // so for some reason it thinks we're dropping back onto the same transform
    // OH is this because the raycast targets aren't disabled so we're dropping onto the object itself?
    var alreadyHasIcon = transform.childCount > 0;
    if (alreadyHasIcon) return;

    var pointerDrag = eventData.pointerDrag;
    // we want to take the dragged entity and move it in the grid
    // to this slot

    var entity = pointerDrag.GetComponent<EntityController>()?.entity;
    if (entity != null) {
      try {
        scroll.grid.Move(entity, pos);
      } catch (PlayerFacingException e) {
        HUDController.instance.ShowMessage(e.Message);
      }
    }
  }

  public void OnPointerEnter(PointerEventData eventData) {
    // this works
    // if (eventData.pointerDrag == null) return;
    // Debug.Log("OnPointerEnter: " + eventData);
  }

  internal void HandleEntityAdded(Entity entity) {
    var entityGO = Instantiate(entityPrefab, transform);
    Debug.Log($"Instantiated icon at {pos} for " + entity + ": " + entityGO, entityGO);
    entityGO.GetComponent<EntityController>().Initialize(entity);
  }

  internal void HandleEntityRemoved(Entity entity) {
    Debug.Log($"Destroying icon at {pos} for " + entity + ": " + transform.GetChild(0).gameObject, this);
    Destroy(transform.GetChild(0).gameObject);
  }
}
