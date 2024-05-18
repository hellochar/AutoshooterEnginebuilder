using System;
using System.Collections;
using System.Collections.Generic;
using IngameDebugConsole;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour {
  public static PlayerController instance;
  // per second
  public float baseSpeed = 1.0f;
  public float HP = 100;
  public int Score = 0;
  private int m_XP = 0;
  public int Ink = 0;
  public bool isDead => HP <= 0;

  public int XP => m_XP;
  public void GainXP(int amount) {
    var oldLevel = Level0;
    m_XP += Mathf.RoundToInt(amount * GlobalModifiers.instance.XPMultiplier);
    var newLevel = Level0;
    if (oldLevel != newLevel) {
      ActiveReward = RewardChoice.Random(3, LevelUpRewards);
    }
  }
  // TODO scale xp per level
  public int Level0 => Mathf.FloorToInt(XP / 200);
  public int Level1 => Level0 + 1;
  public int XPInLevel => XP - Level0 * 200;
  public float XPPercent => XPInLevel / 200.0f;

  public float Mana = 100, MaxMana = 100;
  public float ManaRegen = 10;

  [Serializable]
  public class RewardChoice {
    public List<SpellModifier> rewards = new ();

    public static RewardChoice Random(int num, List<SpellModifier> poolOriginal) {
      List<SpellModifier> rewards = new ();
      // pick num random rewards, without replacement
      List<SpellModifier> pool = new (poolOriginal);
      for (int i = 0; i < num; i++) {
        var index = UnityEngine.Random.Range(0, pool.Count);
        rewards.Add(pool[index]);
        pool.RemoveAt(index);
      }
      return new RewardChoice { rewards = rewards };
    }
  }

  public List<SpellModifier> LevelUpRewards;

  private RewardChoice m_activeReward;
  public RewardChoice ActiveReward {
    get => m_activeReward;
    private set {
      m_activeReward = value;
      OnRewardChoice?.Invoke(value);
    }
  }
  public event Action<RewardChoice> OnRewardChoice;

  public void ApplyReward(Entity entity, SpellModifier reward) {
    entity.ApplyReward(reward);
    ActiveReward = null;
  }

  void Awake() {
    instance = this;
  }

  void Start() {
    DebugLogConsole.AddCommandInstance("SetHP", "Set the player's HP", "SetHP", this);
    DebugLogConsole.AddCommandInstance("SetSpeed", "Set the player's speed", "SetSpeed", this);
    DebugLogConsole.AddCommandInstance("SetSize", "Set the player's size", "SetSize", this);
    DebugLogConsole.AddCommandInstance("ZoomCamera", "Zoom the camera", "ZoomCamera", this);
    DebugLogConsole.AddCommandInstance("LevelUp", "Level up", "DebugLevelUp", this);

    // ActiveReward = RewardChoice.Random(3, LevelUpRewards);
  }

  void DebugLevelUp() {
    GainXP(200);
  }

  private void SetHP(float HP) {
    this.HP = HP;
  }

  private void SetSpeed(float speed) {
    baseSpeed = speed;
  }

  private void SetSize(float size) {
    transform.localScale = new Vector3(size, size, 1);
  }

  private void ZoomCamera(float size) {
    CameraController.instance.GetComponent<Camera>().orthographicSize = size;
    CameraController.instance.initialOffset = new Vector3(0, -size / 3, -10);
  }

  internal void Damage(Enemy enemy) {
    HP -= enemy.damage;
  }

  private Vector2 lastMoveInput = Vector2.zero;
  void OnMove(InputValue value) {
    lastMoveInput = value.Get<Vector2>();
    // Debug.Log($"Move: {lastMoveInput}");

    // var inputRaw = new Vector2(horizontal, vertical);
    // var rawMagnitude = inputRaw.magnitude;
    // var clampedMagnitude = rawMagnitude > 1 ? 1 : rawMagnitude;
    // var inputNormalized = inputRaw.normalized * clampedMagnitude;

    // var velocity = inputNormalized * baseSpeed;

    // var velocity = input * baseSpeed;

    // var offset = velocity * Time.deltaTime;
    // transform.position += new Vector3(offset.x, offset.y, 0);

  }

  // Update is called once per frame
  void Update() {
    TickPauseGame();
    if (isDead) {
      GetComponentInChildren<SpriteRenderer>().color = new Color(1, 0, 0, 1.0f);
      return;
    }
    RegenMana();
    Move();
  }

  private void RegenMana() {
    Mana = Mathf.Clamp(Mana + ManaRegen * Time.deltaTime, 0, MaxMana);
  }

  private void Move() {
    // move around
    // var horizontal = Input.GetAxis("Horizontal");
    // var vertical = Input.GetAxis("Vertical");
    // var input = moveAction.action.ReadValue<Vector2>();
    // Debug.Log($"Move: {input}");
    var velocity = lastMoveInput * baseSpeed;

    var offset = velocity * Time.deltaTime;
    transform.position += new Vector3(offset.x, offset.y, 0);

  }

  private void TickPauseGame() {
    bool isConsoleOpen = DebugLogManager.Instance.IsLogWindowVisible;
    bool isRewardsOpen = ActiveReward != null;
    if (isConsoleOpen || isRewardsOpen) {
      Time.timeScale = 0;
    } else {
      Time.timeScale = 1;
    }
  }

  public bool TryCast(SpellInstance instance) {
    var manaCost = instance.stats.manaCost;
    if (Mana >= manaCost) {
      Mana -= manaCost;
      return true;
    }

    return false;
  }
}
