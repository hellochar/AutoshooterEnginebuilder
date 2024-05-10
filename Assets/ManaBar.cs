using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManaBar : MonoBehaviour {
  Image image;
  TMPro.TMP_Text text;
  // Start is called before the first frame update
  void Start() {
    image = GetComponent<Image>();
    text = GetComponentInChildren<TMPro.TMP_Text>();
  }

  // Update is called once per frame
  void Update() {
    var player = PlayerController.instance;
    var filled = player.Mana / player.MaxMana;
    image.fillAmount = filled;
    text.text = $"{player.Mana.ToString(".0")}/{player.MaxMana}";
  }
}
