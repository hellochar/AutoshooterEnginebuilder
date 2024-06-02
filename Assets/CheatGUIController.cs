using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

public class CheatGUIController : MonoBehaviour {
  public GameObject cheatPropertyPrefab;
  public static IEnumerable<GUIProperty> ComputeProperties(object obj, Action<float>? postSetter = null) {
    var type = obj.GetType();
    var fields = type.GetFields().Where(field => field.IsDefined(typeof(CheatGUIPropertyAttribute), false));
    return fields.Select(field => new GUIProperty(field, obj, postSetter));
  }

  public List<GUIProperty> properties;

  void Start() {
    properties = ComputeProperties(GlobalModifiers.instance, (_) => GlobalModifiers.instance.Save())
      .Concat(ComputeProperties(PlayerController.instance))
      .ToList();
    properties.Add(new GUIProperty {
      name = "CameraZoom",
      getter = () => CameraController.instance.camera.orthographicSize,
      setter = (val) => PlayerController.instance.ZoomCamera(val)
    });
    // make a property for each field in GlobalModifiers.instance.statsMultiplier
    var fields = typeof(Stats).GetFields(BindingFlags.Public | BindingFlags.Instance);
    foreach (var field in fields) {
      properties.Add(new GUIProperty {
        name = field.Name,
        getter = () => (float)field.GetValue(GlobalModifiers.instance.statsMultiplier),
        setter = (val) => GlobalModifiers.ModifyStats(field.Name, val)
      });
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
  public string name;
  public Func<float> getter;
  public Action<float> setter;

  public GUIProperty() { }

  public GUIProperty(FieldInfo field, object instance, Action<float>? postSetter = null) {
    name = field.Name;
    getter = () => (float)field.GetValue(instance);
    setter = (val) => { field.SetValue(instance, val); postSetter?.Invoke(val); };
  }
}
