using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

[Serializable]
public struct Stats {
  public readonly static Stats zero = new Stats();
  public float manaCost;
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
  public float amount;

  // more of an internal stat to stagger multiple things (like multiple projectiles)
  public float interval;
  public static readonly Stats one = new Stats {
    manaCost = 1,
    damage = 1,
    cooldown = 1,
    speed = 1,
    distancePerCast = 1,
    damagePerSecond = 1,
    size = 1,
    duration = 1,
    debuffDuration = 1,
    range = 1,
    amount = 1,
    interval = 1
  };

  public float this[string name] {
    get {
      var field = typeof(Stats).GetField(name);
      if (field != null) {
        return (float)field.GetValue(this);
      }

      throw new Exception("cannot find stat " + name);
    }

  }

  public Stats With(string name, float value) {
    var result = (object)Clone();
    var field = typeof(Stats).GetField(name);
    if (field != null) {
      field.SetValue(result, value);
      return (Stats)result;
    }

    throw new Exception("cannot find stat " + name);
  }

  public static readonly FieldInfo[] FIELDS = typeof(Stats).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);
  public override string ToString() {
    return $"[Stats] { Describe((name, value) => $"{name}: {value}", " ") }";
  }

  public IEnumerable<(string, float)> GetValues() {
    foreach (var field in FIELDS) {
      yield return (field.Name, (float)field.GetValue(this));
    }
  }

  public string Describe(Func<string, float, string> formatter, string separator = " ", float? ignoreValue = null) {
    return String.Join(
      separator,
      GetValues()
      .Where((tuple) => ignoreValue == null ? true : tuple.Item2 != ignoreValue)
      .Select((tuple) => formatter(tuple.Item1, tuple.Item2)));
  }

  public Stats Clone() {
    return (Stats)MemberwiseClone();
  }

  public static bool operator ==(Stats a, Stats b) {
    return a.Equals(b);
  }

  public static bool operator !=(Stats a, Stats b) {
    return !a.Equals(b);
  }

  // public static bool operator ==(Stats a, Stats b) {
  //   return AreStatsEqual(a, b);
  // }

  // public static bool operator !=(Stats a, Stats b) {
  //   return !AreStatsEqual(a, b);
  // }

  // public override bool Equals(object obj) {
  //   if (obj is Stats other) {
  //     return AreStatsEqual(this, other);
  //   }
  //   return false;
  // }

  // public override int GetHashCode() {
  //   return base.GetHashCode();
  // }

  // private static bool AreStatsEqual(Stats a, Stats b) {
  //   foreach (var field in typeof(Stats).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)) {
  //     var valueA = field.GetValue(a);
  //     var valueB = field.GetValue(b);
  //     if (!valueA.Equals(valueB)) {
  //       return false;
  //     }
  //   }
  //   return true;
  // }

  public Stats Add(Stats other) {
    // // must use object for reflection to work, see https://stackoverflow.com/a/9694607
    // object result = new Stats();
    // foreach (var field in typeof(Stats).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)) {
    //   var thisValue = field.GetValue(this);
    //   var otherValue = field.GetValue(other);
    //   var resultValue = (float)thisValue + (float)otherValue;
    //   field.SetValue(result, resultValue);
    //   // Debug.Log($"{field.Name}: {thisValue} + {otherValue} = {resultValue}. Was set to {field.GetValue(result)}.");
    // }
    // return (Stats)result;
    Stats result = new Stats {
      manaCost = manaCost + other.manaCost,
      damage = damage + other.damage,
      cooldown = cooldown + other.cooldown,
      speed = speed + other.speed,
      distancePerCast = distancePerCast + other.distancePerCast,
      damagePerSecond = damagePerSecond + other.damagePerSecond,
      size = size + other.size,
      duration = duration + other.duration,
      debuffDuration = debuffDuration + other.debuffDuration,
      range = range + other.range,
      amount = amount + other.amount,
      interval = interval + other.interval
    };
    return result;
  }

  private float ScaleIgnoreZero(float value, float scalar) {
    return scalar != 0 ? value * scalar : value;
  }

  internal Stats ScaleIgnoreZeros(Stats statScale) {
    // object result = new Stats();
    // foreach (var field in typeof(Stats).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance)) {
    //   var thisValue = field.GetValue(this);
    //   var scaleValue = field.GetValue(statScale);
    //   if ((float)scaleValue != 0) {
    //     var resultValue = (float)thisValue * (float)scaleValue;
    //     field.SetValue(result, resultValue);
    //   } else {
    //     field.SetValue(result, thisValue);
    //   }
    // }
    // return (Stats)result;
    Stats result = new Stats {
      manaCost = ScaleIgnoreZero(manaCost, statScale.manaCost),
      damage = ScaleIgnoreZero(damage, statScale.damage),
      cooldown = ScaleIgnoreZero(cooldown, statScale.cooldown),
      speed = ScaleIgnoreZero(speed, statScale.speed),
      distancePerCast = ScaleIgnoreZero(distancePerCast, statScale.distancePerCast),
      damagePerSecond = ScaleIgnoreZero(damagePerSecond, statScale.damagePerSecond),
      size = ScaleIgnoreZero(size, statScale.size),
      duration = ScaleIgnoreZero(duration, statScale.duration),
      debuffDuration = ScaleIgnoreZero(debuffDuration, statScale.debuffDuration),
      range = ScaleIgnoreZero(range, statScale.range),
      amount = ScaleIgnoreZero(amount, statScale.amount),
      interval = ScaleIgnoreZero(interval, statScale.interval)
    };
    return result;
  }
}
