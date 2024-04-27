using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarPickup : MonoBehaviour {
  private GameObject avatar;
  public float pickupDistance = 1.0f;
  public Spell spell;
  public SpellModifier modifier;
  void Start() {
    avatar = GameObject.Find("Avatar");
    if (spell != null) {
      GetComponent<SpriteRenderer>().sprite = spell.icon;
    }
    if (modifier != null) {
      GetComponent<SpriteRenderer>().sprite = modifier.icon;
      // GetComponentInChildren<TMPro.TMP_Text>().text = modifier.name;
    }
  }

  void Update() {
    // if we're close enough to the avatar, pick it up
    if (avatar == null) {
      return;
    }

    Vector3 direction = avatar.transform.position - transform.position;
    float distance = direction.magnitude;
    if (distance < pickupDistance) {

      if (spell != null) {
        avatar.GetComponent<Spellbook>().Add(spell);
        Destroy(gameObject);
      }

      else if (modifier != null) {
        avatar.GetComponent<Spellbook>().AddModifier(modifier);
        Destroy(gameObject);
      }

    }
  }
}
