using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HUDController : MonoBehaviour {
  public TMPro.TMP_Text HUDText;
  public Level level;
  // Update is called once per frame
  void Update() {
    var elapsed = level.elapsed;
    // convert to mm:ss
    var format = TimeSpan.FromSeconds(elapsed).ToString(@"mm\:ss");
    var avatar = PlayerController.instance;

    HUDText.text = $"{format}\nHP: {avatar.HP}/100\nXP: {avatar.XP}\t\tInk: {avatar.Ink}\t\tScore: {avatar.Score}";
  }
}
