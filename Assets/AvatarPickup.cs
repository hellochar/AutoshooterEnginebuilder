using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarPickup : MonoBehaviour {
  private GameObject avatar;
  public float pickupDistance = 1.0f;
  public Spell spell;
  void Start() {
    avatar = GameObject.Find("Avatar");
    GetComponent<SpriteRenderer>().sprite = spell.icon;
  }

  void Update() {
    // if we're close enough to the avatar, pick it up
    if (avatar == null) {
      return;
    }
    Vector3 direction = avatar.transform.position - transform.position;
    float distance = direction.magnitude;
    if (distance < pickupDistance) {
      // add the spell to the avatar's spellbook
      avatar.GetComponent<Spellbook>().Add(spell);
      // destroy this object
      Destroy(gameObject);
    }
  }
}
