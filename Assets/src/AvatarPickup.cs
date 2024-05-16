using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UIElements;

public class AvatarPickup : MonoBehaviour {
  public float pickupDistance = 1.0f;
  public Spell spell;
  public SpellModifier modifier;
  public int XP = 0;

  [MinMaxSlider(0, 1000)]
  public Vector2 InkRange;
  void Start() {
    var icon = spell?.icon ?? modifier?.icon;
    if (icon != null) {
      GetComponent<SpriteRenderer>().enabled = true;
      GetComponentInChildren<TMPro.TMP_Text>().enabled = false;
      GetComponent<SpriteRenderer>().sprite = icon;
    } else {
      var name = spell?.name ?? modifier?.name;

      GetComponent<SpriteRenderer>().enabled = false;
      GetComponentInChildren<TMPro.TMP_Text>().enabled = true;
      GetComponentInChildren<TMPro.TMP_Text>().text = name;
    }
  }

  void Update() {
    // if we're close enough to the avatar, pick it up
    var avatar = PlayerController.instance;

    Vector3 direction = avatar.transform.position - transform.position;
    float distance = direction.magnitude;
    if (distance < pickupDistance) {

      if (spell != null || modifier != null) {
        var grid = avatar.GetComponent<Scroll>().grid;
        bool added = false;
        while (!added) {
          Vector2Int position = new Vector2Int(Random.Range(0, grid.width), Random.Range(0, grid.height));
          if (modifier == null) {
            modifier = ScriptableObject.CreateInstance<SpellModifier>();
          }
          added = grid.Add(new Entity { spell = spell, modifier = modifier, position = position });
        }
      }

      avatar.GetComponent<PlayerController>().XP += XP;
      avatar.GetComponent<PlayerController>().Ink += Mathf.RoundToInt(Random.Range(InkRange.x, InkRange.y));

      Destroy(gameObject);
    }
  }
}
