using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EntityController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
  [SerializeReference]
  public Entity entity;
  public Image image;
  public TMPro.TMP_Text text;
  public TMPro.TMP_Text levelText;
  public void Initialize(Entity entity) {
    this.entity = entity;
    image.sprite = entity.Icon;
    if (entity.Icon == null) {
      image.enabled = false;
      text.text = entity.Name;
    } else {
      text.enabled = false;
    }
    levelText.text = entity.level.ToString();
    gameObject.SetActive(true);
  }

  RectTransform rt;
  void Start() {
    rt = GetComponent<RectTransform>();
  }

  void Update() {
    levelText.text = entity.level.ToString();
  }

  Vector2 initialAnchoredPosition;
  public void OnBeginDrag(PointerEventData eventData) {
    Debug.Log("OnBeginDrag: " + eventData);
    image.raycastTarget = false;
    text.raycastTarget = false;
    initialAnchoredPosition = rt.anchoredPosition;
  }

  public void OnDrag(PointerEventData eventData) {
    // Debug.Log(eventData);
    rt.position += (Vector3) eventData.delta;
  }

  public void OnEndDrag(PointerEventData eventData) {
    Debug.Log("OnEndDrag: " + eventData);
    image.raycastTarget = true;
    text.raycastTarget = true;

    // in case of a failed drop, return to initial position
    if (entity.InGrid) {
      rt.anchoredPosition = initialAnchoredPosition;
    } else {
      // we're a free-floating entity and should let the user drag us around
      // if we're partially offscreen, move us back onscreen
      var rect = rt.rect;
      var pos = rt.anchoredPosition;
      var buffer = 10;
      if (pos.x < buffer + rect.width) {
        pos.x = buffer + rect.width;
      } else if (pos.x > Screen.width - buffer - rect.width) {
        pos.x = Screen.width - buffer - rect.width;
      } else if (pos.y < buffer + rect.height) {
        pos.y = buffer + rect.height;
      } else if (pos.y > Screen.height - buffer - rect.height) {
        pos.y = Screen.height - buffer - rect.height;
      }
      // if (pos.x < -rect.width + buffer) {
      //   pos.x = -rect.width + buffer;
      // } else if (pos.x > Screen.width - buffer) {
      //   pos.x = Screen.width - buffer;
      // } else if (pos.y < -rect.height + buffer) {
      //   pos.y = -rect.height + buffer;
      // } else if (pos.y > Screen.height - buffer) {
      //   pos.y = Screen.height - buffer;
      // }
    }
  }
}
