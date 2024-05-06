using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class SpellbookController : MonoBehaviour {
  public GameObject spellIconPrefab;
  public GameObject leftPage;
  public GameObject rightPage;
  public Spellbook spellbook;

  void CreateIcon(Spell spell, GameObject page) {
    var icon = Instantiate(spellIconPrefab, page.transform);
    icon.GetComponent<Image>().sprite = spell.icon;
    icon.GetComponentInChildren<TMPro.TMP_Text>().enabled = false;
    icon.SetActive(true);
  }

  void RemoveIcon(Spell spell, GameObject page) {
    foreach (Transform child in page.transform) {
      // lol...
      if (child.GetComponent<Image>().sprite == spell.icon) {
        Destroy(child.gameObject);
        break;
      }
    }
  }

  void CreateModifier(SpellModifier modifier, GameObject page) {
    var icon = Instantiate(spellIconPrefab, page.transform);
    icon.GetComponent<Image>().sprite = modifier.icon;
    icon.GetComponentInChildren<TMPro.TMP_Text>().enabled = false;
    // icon.GetComponent<Image>().enabled = false;
    // icon.GetComponentInChildren<TMPro.TMP_Text>().text = modifier.name;
    icon.SetActive(true);
  }

  void RemoveModifier(SpellModifier modifier, GameObject page) {
    foreach (Transform child in page.transform) {
      // lol...
      if (child.GetComponentInChildren<TMPro.TMP_Text>().text == modifier.name) {
        Destroy(child.gameObject);
        break;
      }
    }
  }

  void Start() {
    foreach (var spell in spellbook.Spells) {
      CreateIcon(spell, leftPage);
    }
    spellbook.OnSpellAdded += (spell) => {
      CreateIcon(spell, leftPage);
    };
    spellbook.OnSpellRemoved += (spell) => {
      RemoveIcon(spell, leftPage);
    };

    spellbook.OnModifierAdded += (modifier) => {
      CreateModifier(modifier, rightPage);
    };
    spellbook.OnModifierRemoved += (modifier) => {
      RemoveModifier(modifier, rightPage);
    };
  }
}
