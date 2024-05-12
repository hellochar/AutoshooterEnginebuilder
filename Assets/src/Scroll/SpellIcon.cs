using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SpellIcon : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler {
  public Entity entity;
  public Image image;
  public TMPro.TMP_Text text;
  public TMPro.TMP_Text levelText;
  public void Initialize(Entity entity) {
    this.entity = entity;
    var icon = entity.spell?.icon ?? entity.modifier?.icon;
    image.sprite = icon;
    if (icon == null) {
      image.enabled = false;
      text.text = entity.spell?.name ?? entity.modifier?.name;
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
