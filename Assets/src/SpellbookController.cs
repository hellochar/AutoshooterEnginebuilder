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
    icon.SetActive(true);
  }

  void Start() {
    foreach (var spell in spellbook.Spells) {
      CreateIcon(spell, leftPage);
    }
    spellbook.OnSpellAdded += (spell) => {
      CreateIcon(spell, leftPage);
    };
    spellbook.OnSpellRemoved += (spell) => {
      var pageObject = leftPage;
      foreach (Transform child in pageObject.transform) {
        if (child.GetComponent<Image>().sprite == spell.icon) {
          Destroy(child.gameObject);
          break;
        }
      }
    };
  }
}
