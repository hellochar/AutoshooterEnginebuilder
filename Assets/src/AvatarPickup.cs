using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UIElements;

public class AvatarPickup : MonoBehaviour {
  public float pickupDistance = 1.0f;
  [SerializeReference, SubclassSelector]
  public Entity entity;
  public int XP = 0;

  [MinMaxSlider(0, 1000)]
  public Vector2 InkRange;

#if UNITY_EDITOR
  void OnValidate() {
    Debug.Log("OnValidate " + entity?.Name ?? "");
    UnityEditor.EditorApplication.delayCall += () => {
      if (entity != null) {
        SetIconAndName();
      }
    };
  }
#endif

  void SetIconAndName() {
    if (entity != null) {
      var icon = entity?.Icon;
      if (icon != null) {
        GetComponent<SpriteRenderer>().enabled = true;
        GetComponentInChildren<TMPro.TMP_Text>().enabled = false;
        GetComponent<SpriteRenderer>().sprite = icon;
      } else {
        var name = entity?.Name;

        GetComponent<SpriteRenderer>().enabled = false;
        GetComponentInChildren<TMPro.TMP_Text>().enabled = true;
        GetComponentInChildren<TMPro.TMP_Text>().text = name;
      }
    }
    // else we assume the prefab has already set the properties for xp and ink drops
  }

  void Start() {
    SetIconAndName();
  }

  void Update() {
    // if we're close enough to the avatar, pick it up
    var avatar = PlayerController.instance;

    Vector3 direction = avatar.transform.position - transform.position;
    float distance = direction.magnitude;
    if (distance < pickupDistance) {

      if (entity != null) {
        if (entity.modifier == null) {
          entity.modifier = ScriptableObject.CreateInstance<SpellModifier>();
        }

        avatar.GetComponent<Scroll>().AddEntity(entity);
      }

      avatar.GainXP(Mathf.RoundToInt(XP * GlobalModifiers.instance.XPMult));
      avatar.Ink += Mathf.RoundToInt(Random.Range(InkRange.x, InkRange.y));

      Destroy(gameObject);
    }
  }
}
