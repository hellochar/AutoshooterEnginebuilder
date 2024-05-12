using System;

// TODO look at https://stackoverflow.com/a/2852595
public class StatsCache {
  Func<Stats, Stats, Stats> func;

  public StatsCache(Func<Stats, Stats, Stats> func) {
    this.func = func;
  }

  Stats cachedIn1, cachedIn2, cachedOut;

  public Stats Get(Stats in1, Stats in2) {
    // this doesn't actually save any resources; the equality check is just as expensive
    bool equal = in1 == cachedIn1 && in2 == cachedIn2;
    if (!equal) {
      cachedIn1 = in1;
      cachedIn2 = in2;
      cachedOut = func(in1, in2);
    }
    return cachedOut;
  }
}
