using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class CheatGUIController : MonoBehaviour {
  public GameObject cheatPropertyPrefab;
  public static IEnumerable<GUIProperty> LoadAndComputeProperties(UnityEngine.Object @object) {
    var type = @object.GetType();
    var fields = type.GetFields().Where(field => field.IsDefined(typeof(CheatGUIPropertyAttribute), false));
    return fields.Select(field => GUIProperty.MakeFromField(field, @object));
  }

  public List<GUIProperty> properties;

  void Start() {
    properties = LoadAndComputeProperties(GlobalModifiers.instance)
      .Concat(LoadAndComputeProperties(PlayerController.instance))
      .ToList();
    properties.Add(new GUIProperty {
      context = "global",
      name = "CameraZoom",
      getter = () => CameraController.instance.camera.orthographicSize,
      setter = (val) => PlayerController.instance.ZoomCamera(val)
    }.LoadFromPlayerPrefs());
    properties.Add(new GUIProperty {
      context = "global",
      name = "playerSize",
      getter = () => PlayerController.instance.transform.localScale.x,
      setter = (val) => PlayerController.instance.transform.localScale = new Vector3(val, val, 1)
    }.LoadFromPlayerPrefs());
    // make a property for each field in GlobalModifiers.instance.statsMultiplier
    var fields = typeof(Stats).GetFields(BindingFlags.Public | BindingFlags.Instance);
    foreach (var field in fields) {
      properties.Add(new GUIProperty {
        context = "statsMultiplier",
        name = field.Name,
        getter = () => (float)field.GetValue(GlobalModifiers.instance.statsMultiplier),
        setter = (val) => GlobalModifiers.ModifyStats(field.Name, val)
      }.LoadFromPlayerPrefs());
    }

    foreach (var property in properties) {
      var go = Instantiate(cheatPropertyPrefab, transform);
      go.GetComponent<CheatPropertyController>().ConfiguredWith(property);
    }
  }
}

[System.AttributeUsage(System.AttributeTargets.Field)]
public class CheatGUIPropertyAttribute : System.Attribute {
  public CheatGUIPropertyAttribute() { }
}

public class GUIProperty {
  public string context;
  public string name;
  public Func<float> getter;
  public Action<float> setter;

  string PlayerPrefsKey => $"{context}.{name}";
  string PlayerPrefsKeyDefault => $"{PlayerPrefsKey}.default";
  public GUIProperty LoadFromPlayerPrefs() {
    float @default = getter();
    float savedDefault = PlayerPrefs.GetFloat(PlayerPrefsKeyDefault, @default);
    Debug.Log("default: " + @default + ", savedDefault: " + savedDefault);

    if (@default == savedDefault) {
      // we're still using the same initial values as was last saved
      float modified = PlayerPrefs.GetFloat(PlayerPrefsKey, @default);
      setter(modified);
    } else {
      PlayerPrefs.SetFloat(PlayerPrefsKeyDefault, @default);
      SaveToPlayerPrefs();
    }
    return this;
  }

  private void SaveToPlayerPrefs() {
    PlayerPrefs.SetFloat(PlayerPrefsKey, getter());
    PlayerPrefs.Save();
  }

  public void SetAndSave(float v) {
    setter(v);
    SaveToPlayerPrefs();
  }

  public static GUIProperty MakeFromField(FieldInfo field, UnityEngine.Object instance) {
    var property = new GUIProperty {
      context = instance.name,
      name = field.Name,
      getter = () => (float)field.GetValue(instance),
      setter = (val) => field.SetValue(instance, val),
    };
    property.LoadFromPlayerPrefs();
    return property;
  }
}
