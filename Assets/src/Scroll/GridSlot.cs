using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GridSlot : MonoBehaviour, IDropHandler, IPointerEnterHandler {
  public void OnDrop(PointerEventData eventData) {
    var alreadyHasIcon = transform.childCount > 0;
    if (alreadyHasIcon) return;

    var pointerDrag = eventData.pointerDrag;
    // we want to take the dragged entity and move it in the grid
    // to this slot
    var scrollController = GetComponentInParent<ScrollController>();
    var myIndex = transform.GetSiblingIndex();
    var myPos = new Vector2Int(myIndex % scrollController.scroll.grid.width, myIndex / scrollController.scroll.grid.width);

    var entity = pointerDrag.GetComponent<EntityController>()?.entity;
    if (entity != null) {
      scrollController.scroll.grid.Move(entity, myPos);
    }
  }

  public void OnPointerEnter(PointerEventData eventData) {
    // this works
    // if (eventData.pointerDrag == null) return;
    // Debug.Log("OnPointerEnter: " + eventData);
  }
}
