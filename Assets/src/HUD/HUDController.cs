using System;
using System.Collections;
using System.Collections.Generic;
using IngameDebugConsole;
using UnityEngine;

public class HUDController : MonoBehaviour {
  internal static HUDController instance;
  public TMPro.TMP_Text HUDText;
  public Level level;
  public ErrorMessageController errorMessageController;
  public CheatGUIController cheatGUIController;

  void Awake() {
    instance = this;
  }

  void Update() {
    var elapsed = level.elapsed;
    // convert to mm:ss
    var format = TimeSpan.FromSeconds(elapsed).ToString(@"mm\:ss");
    var avatar = PlayerController.instance;

    HUDText.text = $"{format}\nHP: {avatar.HP}/100\tXP: {avatar.XP}\tInk: {avatar.Ink}\nDepth: {Level.activeLevel.Depth}\tScore: {avatar.Score}";
    cheatGUIController.gameObject.SetActive(DebugLogManager.Instance.IsLogWindowVisible);
  }

  internal void ShowMessage(string message) {
    errorMessageController.ShowMessage(message);
  }
}
