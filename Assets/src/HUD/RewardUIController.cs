using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RewardUIController : MonoBehaviour {
  public GameObject[] RewardOptions;
  void Start() {
    PlayerController.instance.OnRewardChoice += HandleRewardChoice;
    HandleRewardChoice(PlayerController.instance.ActiveReward);
  }

  void SetActive() {
    var active = PlayerController.instance.ActiveReward != null;
    gameObject.SetActive(active);
    if (active) {
      ScrollController.instance.gameObject.SetActive(true);
    }
  }

  private void HandleRewardChoice(PlayerController.RewardChoice choice) {
    SetActive();
    for (int i = 0; i < RewardOptions.Length; i++) {
      var option = RewardOptions[i];
      var mergeReward = choice?.mergeRewards.ElementAtOrDefault(i);
      var gridReward = choice?.gridRewards.ElementAtOrDefault(i);
      if (mergeReward != null) {
        option.SetActive(true);
        option.GetComponent<RewardOption>().SetRewardMerge(mergeReward);
      } else if (gridReward != null) {
        option.SetActive(true);
        option.GetComponent<RewardOption>().SetRewardGrid(gridReward);
      } else {
        option.SetActive(false);
      }
    }
  }
}
