using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CheatPropertyController : MonoBehaviour {
  public Button minus;
  public TMP_Text label;
  public Button plus;
  public GUIProperty property;
  internal void ConfiguredWith(GUIProperty property) {
    this.property = property;
    minus.onClick.AddListener(() => property.SetAndSave(property.getter() * 0.95f));
    plus.onClick.AddListener(() => property.SetAndSave(property.getter() / 0.95f));
  }

  void Update() {
    label.text = $"{property.name}: {property.getter():0.###}";
  }
}
