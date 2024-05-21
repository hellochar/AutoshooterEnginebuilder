using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class RewardOption : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
  public Image image;
  private Image background;
  public TMPro.TMP_Text text;
  [SerializeReference]
  public SpellModifier mergeReward;
  [SerializeReference]
  public Entity gridReward;
  public int index => transform.GetSiblingIndex();

  void OnValidate() {
    background = GetComponent<Image>();
  }

  internal void SetRewardMerge(SpellModifier mergeReward) {
    this.mergeReward = mergeReward;
    image.sprite = mergeReward.icon;
    text.text = $"{mergeReward.Description}";
  }

  internal void SetRewardGrid(Entity gridReward) {
    this.gridReward = gridReward;
    image.sprite = gridReward.Icon;
    text.text = $"{gridReward.Name}";
  }

  Vector3 beginDragInitialLocalPosition;
  public void OnBeginDrag(PointerEventData eventData) {
    image.raycastTarget = false;
    text.raycastTarget = false;
    background.raycastTarget = false;
    beginDragInitialLocalPosition = transform.localPosition;
  }

  public void OnDrag(PointerEventData eventData) {
    transform.position = eventData.position;
  }

  GridSlot HoveredSlot(PointerEventData ped) => ped.pointerCurrentRaycast.gameObject?.GetComponent<GridSlot>();
  EntityController HoveredEntity(PointerEventData ped) => ped.pointerCurrentRaycast.gameObject?.GetComponent<EntityController>();

  public void OnEndDrag(PointerEventData eventData) {
    if (mergeReward != null) {
      TryApplyMergeReward(eventData);
    } else if (gridReward != null) {
      TryApplyGridReward(eventData);
    }

    // Reset the position of the reward option
    transform.localPosition = beginDragInitialLocalPosition;
    image.raycastTarget = true;
    text.raycastTarget = true;
    background.raycastTarget = true;
  }

  private void TryApplyGridReward(PointerEventData eventData) {
    var slot = HoveredSlot(eventData);
    if (slot != null) {
      PlayerController.instance.ApplyGridReward(slot, gridReward);
    }
  }

  private void TryApplyMergeReward(PointerEventData eventData) {
    // Apply the reward to the target entity
    var entityController = HoveredEntity(eventData);
    // Debug.Log(eventData);
    // Debug.Log(eventData.pointerCurrentRaycast.gameObject);
    // Debug.Log($"Dropped {reward} on {spell}");
    if (entityController != null && entityController.entity.spell != null) {
      PlayerController.instance.ApplyMergeReward(entityController.entity, mergeReward);
    }

  }
}
