using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using IngameDebugConsole;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class PlayerController : MonoBehaviour {
  public static PlayerController instance;
  public float baseSpeed {
    get => GlobalModifiers.instance.PlayerSpeed;
    set => GlobalModifiers.instance.PlayerSpeed = value;
  }
  public float size {
    get => GlobalModifiers.instance.PlayerSize;
    set => GlobalModifiers.instance.PlayerSize = value;
  }

  public float HP = 100;
  public int Score = 0;
  public int Ink = 0;
  public bool isDead => HP <= 0;

  private int m_XP = 0;
  public int XP => m_XP;

  public int Level0 { get; private set; }
  public int Level1 => Level0 + 1;
  // the XP needed to complete the given level, starting at level 1.
  public static int XPNeededFor(int level0) {
    return 70 + 20 * level0 + 10 * level0 * level0;
  }
  public void GainXP(int amount) {
    m_XP += Mathf.RoundToInt(amount * GlobalModifiers.instance.XPMult);
    // TODO handle gaining more than one level at a time.
    if (m_XP > XPNeededFor(Level0)) {
      m_XP -= XPNeededFor(Level0);
      Level0 += 1;
      // ActiveReward = RewardChoice.CreateRandomMergeRewards(3, LevelUpRewards);
      // if (Level0 % 2 == 0) {
      //   ActiveReward = RewardChoice.CreateRandomGridRewards(3, LevelUpRewards.Select(m => new Entity { modifier = m }).ToList());
      // } else {
        ShowSpellRewards();
      // }
    }
  }

  public float XPPercent => m_XP / XPNeededFor(Level0);

  public float Mana = 100, MaxMana = 100;
  public float ManaRegen = 10;

  [Serializable]
  public class RewardChoice {
    // rewards that the user drags onto an existing spell and we Merge() the modifiers
    public List<SpellModifier> mergeRewards = new ();
    // Entities that the user drags onto the grid
    public List<Entity> gridRewards = new ();

    public static RewardChoice CreateRandomMergeRewards(int num, List<SpellModifier> poolOriginal) {
      return new RewardChoice { mergeRewards = poolOriginal.Shuffle().Take(num).ToList() };
    }

    public static RewardChoice CreateRandomGridRewards(int num, List<Entity> poolOriginal) {
      return new RewardChoice { gridRewards = poolOriginal.Shuffle().Take(num).ToList() };
    }
  }

  public List<SpellModifier> LevelUpRewards;
  public List<Spell> GridRewardPool => Level.activeLevel.description.spells;

  private RewardChoice m_activeReward;
  public RewardChoice ActiveReward {
    get => m_activeReward;
    private set {
      m_activeReward = value;
      OnRewardChoice?.Invoke(value);
    }
  }
  public event Action<RewardChoice> OnRewardChoice;

  public void ShowSpellRewards() {
    var existingSpells = GetComponent<Scroll>().grid.Entities.Select(e => e.spell).NotNull().Distinct();
    var reward1 = existingSpells.Any() ? existingSpells.PickRandom(1) : GridRewardPool.PickRandom(1);
    // pick something not already in the grid
    var otherRewards = GridRewardPool.Except(existingSpells).PickRandom(2);

    // ActiveReward = RewardChoice.CreateRandomGridRewards(3, GridRewardPool.Select(s => new Entity { spell = s }).ToList());
    ActiveReward = new RewardChoice { gridRewards = reward1.Concat(otherRewards).Select(s => new Entity { spell = s }).ToList() };
  }

  public void ShowModifierRewards() {
    ActiveReward = RewardChoice.CreateRandomGridRewards(3, LevelUpRewards.Select(m => new Entity { modifier = m }).ToList());
  }

  public void ApplyMergeReward(Entity entity, SpellModifier reward) {
    entity.ApplyMergeReward(reward);
    ActiveReward = null;
  }

  internal void ApplyGridReward(GridSlot slot, Entity gridReward) {
    var scroll = GetComponent<Scroll>();
    gridReward.position = slot.pos;
    if (scroll.grid.Add(gridReward)) {
      ActiveReward = null;
    }
  }

  void OnValidate() {
    transform.localScale = new Vector3(size, size, 1);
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

    ShowSpellRewards();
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
    this.size = size;
  }

  public void ZoomCamera(float size) {
    CameraController.instance.camera.orthographicSize = size;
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
    if (transform.localScale.x != size) {
      transform.localScale = new Vector3(size, size, 1);
    }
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

  public TileBase walkingTile => Level.activeLevel.generator.tilemap.GetTile(Level.activeLevel.generator.tilemap.WorldToCell(transform.position));

  float GetSpeedMultiplier() {
    var brick = Level.activeLevel.generator.brick;
    if (walkingTile == brick) {
      return 1.35f;
    }
    return 1;
  }

  private void Move() {
    // move around
    // var horizontal = Input.GetAxis("Horizontal");
    // var vertical = Input.GetAxis("Vertical");
    // var input = moveAction.action.ReadValue<Vector2>();
    // Debug.Log($"Move: {input}");
    var velocity = lastMoveInput.normalized * baseSpeed * GetSpeedMultiplier();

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
