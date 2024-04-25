using System;

[Serializable]
public struct Stats {
  // when the ability hits, deal this much damage
  public float damage;
  // for activatable abilities, this is how long between activations
  public float cooldown;
  // speed at which projectiles this ability summons moves
  public float speed;

  // activate this ability whenever the player has moved this distance
  public float distancePerCast;
  // for damage fields, deal this much damage per second to colliding enemies
  public float damagePerSecond;

  // General stat for the size of this ability. Affects projectile size and aoe sizes.
  public float size;
  // Objects that this ability spawns last this long
  public float duration;

  // when this ability hits, apply a debuff for this long
  public float debuffDuration;

  // when this ability activates, search this far around the player for valid targets
  // TODO how to determine projectiles where range = speed * duration?
  public float range;

  // when this ability spawns objects, spawn this many (default 1)
  // TODO projectile amounts vs poison cloud amounts is very different balance and experience wise;
  // not sure if we should have a single stat for that
  public int amount;

  // more of an internal stat to stagger multiple things (like multiple projectiles)
  public float interval;
}
