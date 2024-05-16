using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardUIController : MonoBehaviour {
  public GameObject[] RewardOptions;
  void Start() {
    PlayerController.instance.OnRewardChoice += HandleRewardChoice;
    HandleRewardChoice(PlayerController.instance.ActiveReward);
  }

  void SetActive() {
    gameObject.SetActive(PlayerController.instance.ActiveReward != null);
  }

  private void HandleRewardChoice(PlayerController.RewardChoice choice) {
    SetActive();
    for (int i = 0; i < RewardOptions.Length; i++) {
      var option = RewardOptions[i];
      if (i < (choice?.rewards?.Count ?? 0)) {
        option.SetActive(true);
        option.GetComponent<RewardOption>().SetReward(choice.rewards[i]);
      } else {
        option.SetActive(false);
      }
    }
  }
}
