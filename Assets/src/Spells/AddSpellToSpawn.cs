using UnityEngine;

[CreateAssetMenu]
public class AddSpellToSpawn : SpellModifier {
  public Spell spell;

  public override void ModifyGameObject(SpellInstance instance, GameObject go) {
    // this makes fire trails add themselves. This is because when we spawn a FireTrail, it ALSO gets modified by this same
    // spell modifier because we're using the original instance's context.

    // how to detect when the game object was spawned through this modifier?
    // for now - remove the context
    go.AddComponent<SpellInstance>().Configure(EmptyContext.Instance, instance.entity);
  }
}
