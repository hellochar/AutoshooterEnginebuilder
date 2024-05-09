using UnityEngine;

[CreateAssetMenu]
public class AddScriptToSpawn : SpellModifier {
  public string behaviourName;

  public override void ModifyGameObject(SpellInstance instance, GameObject go) {
    System.Type type = System.Type.GetType(behaviourName);
    if (type == null) {
      Debug.LogWarning("Could not find type " + behaviourName);
      return;
    }

    go.AddComponent(type);
  }
}
