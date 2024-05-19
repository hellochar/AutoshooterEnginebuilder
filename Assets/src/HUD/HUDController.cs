using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HUDController : MonoBehaviour {
  internal static HUDController instance;
  public TMPro.TMP_Text HUDText;
  public Level level;
  public ErrorMessageController errorMessageController;

  void Awake() {
    instance = this;
  }

  void Update() {
    var elapsed = level.elapsed;
    // convert to mm:ss
    var format = TimeSpan.FromSeconds(elapsed).ToString(@"mm\:ss");
    var avatar = PlayerController.instance;

    HUDText.text = $"{format}\nHP: {avatar.HP}/100\nXP: {avatar.XP}\t\tInk: {avatar.Ink}\t\tScore: {avatar.Score}";
  }

  internal void ShowMessage(string message) {
    errorMessageController.ShowMessage(message);
  }
}
