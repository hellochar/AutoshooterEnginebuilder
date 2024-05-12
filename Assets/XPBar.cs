using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class XPBar : MonoBehaviour {
  Image image;
  TMPro.TMP_Text text;
  public bool showLevelOnly = false;
  // Start is called before the first frame update
  void Start() {
    image = GetComponent<Image>();
    text = GetComponentInChildren<TMPro.TMP_Text>();
  }

  // Update is called once per frame
  void Update() {
    var player = PlayerController.instance;
    var filled = player.XPPercent;
    if (image != null) {
      image.fillAmount = filled;
    }
    text.text = showLevelOnly ? $"{player.Level1}" : $"{player.Level1} {filled:P0}";
  }
}
