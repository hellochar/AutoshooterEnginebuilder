using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpellIcon : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {

  public Entity entity;
  public void Initialize(Entity entity) {
    this.entity = entity;
    var icon = entity.spell?.icon ?? entity.modifier?.icon;
    GetComponent<Image>().sprite = icon;
    if (icon == null) {
      GetComponent<Image>().enabled = false;
      GetComponentInChildren<TMPro.TMP_Text>().text = entity.spell?.name ?? entity.modifier?.name;
    } else {
      GetComponentInChildren<TMPro.TMP_Text>().enabled = false;
    }
    gameObject.SetActive(true);
  }

  RectTransform rt;
  void Start() {
    rt = GetComponent<RectTransform>();
  }

  Vector2 initialAnchoredPosition;
  public void OnBeginDrag(PointerEventData eventData) {
    GetComponent<Image>().raycastTarget = false;
    initialAnchoredPosition = rt.anchoredPosition;
  }

  public void OnDrag(PointerEventData eventData) {
    // Debug.Log(eventData);
    // set recttransform to eventData.delta
    rt.position += (Vector3) eventData.delta;
    // rt.anchoredPosition += eventData.delta;
  }

  public void OnEndDrag(PointerEventData eventData) {
    GetComponent<Image>().raycastTarget = true;
    rt.anchoredPosition = initialAnchoredPosition;
  }
}
