using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RewardOption : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
  public Image image;
  public TMPro.TMP_Text text;
  public SpellModifier reward;
  public int index => transform.GetSiblingIndex();

  internal void SetReward(SpellModifier spellModifier) {
    this.reward = spellModifier;
    image.sprite = spellModifier.icon;
    text.text = $"{spellModifier.Description}";
  }

  Vector3 beginDragInitialLocalPosition;
  public void OnBeginDrag(PointerEventData eventData) {
    image.raycastTarget = false;
    text.raycastTarget = false;
    beginDragInitialLocalPosition = transform.localPosition;
  }

  public void OnDrag(PointerEventData eventData) {
    transform.position = eventData.position;
  }

  EntityController HoveredEntity(PointerEventData ped) => ped.pointerCurrentRaycast.gameObject?.GetComponent<EntityController>();

  public void OnEndDrag(PointerEventData eventData) {
    // Apply the reward to the target entity
    var entityController = HoveredEntity(eventData);
    // Debug.Log(eventData);
    // Debug.Log(eventData.pointerCurrentRaycast.gameObject);
    // Debug.Log($"Dropped {reward} on {spell}");
    if (entityController != null && entityController.entity.spell != null) {
      PlayerController.instance.ApplyReward(entityController.entity, reward);
    }

    // Reset the position of the reward option
    transform.localPosition = beginDragInitialLocalPosition;

    image.raycastTarget = true;
    text.raycastTarget = true;
  }
}
