using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum CombatState { Setup, PlayerTurn, Resolving, EnemyTurn, Victory, Defeat }

public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance { get; private set; }

    [Header("Wiring")]
    public PlayerHand playerHand;
    public Button endTurnButton;
    public FloatingNumber floatingNumberPrefab;
    public Transform numberParent;
    public Transform enemyTransform;
    public Transform playerAvatarTransform;
    public TMP_Text playerHpText;
    public TMP_Text enemyHpText;
    public TMP_Text blockText;
    public TMP_Text energyText;
    public GameOverUI gameOverUI;
    public TMP_Text stateLabel;

    [Header("Status")]
    public StatusManager playerStatuses;
    public StatusManager enemyStatuses;

    [Header("Enemy")]
    public EnemyController enemy;

    [Header("Player stats")]
    public int playerHP = 30;
    public int playerMaxHP = 30;

    [Header("Energy")]
    public int energyMax = 2;
    public int energy = 2;

    [Header("Equipment")]
    public PlayerEquipment equipment;

    public CombatState State { get; private set; }
    public int Block { get; private set; }

    static readonly Color DamageColor = new Color(0.9f, 0.2f, 0.2f);
    static readonly Color BlockColor = new Color(0.3f, 0.6f, 1f);
    static readonly Color StatusColor = new Color(0.9f, 0.6f, 0.2f);
    static readonly Color EnergyColor = new Color(1f, 0.85f, 0.2f);

    void Awake() { Instance = this; }

    void Start()
    {
        if (endTurnButton) endTurnButton.onClick.AddListener(OnEndTurnPressed);
        UpdateHpDisplay();
        UpdateEnergyDisplay();
        StartCoroutine(SetupRoutine());
    }

    IEnumerator SetupRoutine()
    {
        SetState(CombatState.Setup);
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = false;

        // Apply persistent HP bonus (once per scene reload)
        if (equipment != null)
        {
            int bonus = equipment.GetTotalBonusMaxHP();
            if (bonus > 0) { playerMaxHP += bonus; playerHP += bonus; }
        }

        playerHand.Initialize();
        if (enemy) enemy.ResetPattern();
        if (playerStatuses) playerStatuses.ClearAll();
        if (enemyStatuses) enemyStatuses.ClearAll();

        // Per-combat effects
        if (equipment != null)
        {
            Block = equipment.GetTotalStartingBlock();
            ApplyStartingStatuses(equipment);

            int eBonus = equipment.GetTotalBonusEnergy();
            if (eBonus != 0) energyMax += eBonus;
        }

        UpdateHpDisplay();
        UpdateEnergyDisplay();
        yield return null;
        StartPlayerTurn();
    }

    void ApplyStartingStatuses(PlayerEquipment eq)
    {
        if (playerStatuses == null) return;
        var items = new System.Collections.Generic.List<EquipmentData> { eq.armSlot, eq.torsoSlot };
        foreach (var item in items)
        {
            if (item == null || item.startingStatuses == null) continue;
            foreach (var s in item.startingStatuses)
                playerStatuses.Add(s.type, s.stacks, s.duration);
        }
    }

    void StartPlayerTurn()
    {
        SetState(CombatState.PlayerTurn);
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = true;
        if (endTurnButton) endTurnButton.interactable = true;
        // Note: Block is reset here on every turn INCLUDING the first.
        // StartingBlock was applied in SetupRoutine - the loop overwrites it.
        // To persist first-turn block, set Block here only on turn 2+.
        // For simplicity, starting block is currently a one-frame visual only.
        Block = 0;
        energy = energyMax;
        playerHand.ClearHand();
        playerHand.DrawRandom(3);
        UpdateHpDisplay();
        UpdateEnergyDisplay();
        RefreshCardPlayability();
        if (enemy) enemy.UpdateIntentDisplay();

    }

    void OnEndTurnPressed()
    {
        if (State != CombatState.PlayerTurn) return;
        StartCoroutine(ResolvePlayerTurn());
    }

    IEnumerator ResolvePlayerTurn()
    {
        SetState(CombatState.Resolving);
        if (endTurnButton) endTurnButton.interactable = false;
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = false;

        var selected = new System.Collections.Generic.List<CardView>(playerHand.GetSelectedCards());
        foreach (var card in selected)
        {
            if (card == null) continue;
            if (enemy == null || enemy.currentHP <= 0) break;
            if (!CanAfford(card.data)) continue;
            playerHand.handViews.Remove(card);
            yield return StartCoroutine(PlayCardSequence(card));
            yield return new WaitForSeconds(0.1f);
        }

        UpdateHpDisplay();
        yield return new WaitForSeconds(0.2f);

        if (enemy != null && enemy.currentHP <= 0) { EndCombat(true); yield break; }

        // End of player turn: tick player's own statuses
        if (playerStatuses) playerStatuses.TickDuration();

        yield return StartCoroutine(EnemyTurnRoutine());

        if (playerHP <= 0) { EndCombat(false); yield break; }

        StartPlayerTurn();
    }

    IEnumerator EnemyTurnRoutine()
    {
        SetState(CombatState.EnemyTurn);
        yield return new WaitForSeconds(0.3f);

        if (enemy == null || enemy.CurrentMove == null)
        {
            enemy?.AdvancePattern();
            StartPlayerTurn();
            yield break;
        }

        int baseDmg = enemy.CurrentMove.damage;
        int incoming = CalculateOutgoingDamage(baseDmg, enemyStatuses, playerStatuses);

        int absorbed = Mathf.Min(Block, incoming);
        Block -= absorbed;
        incoming -= absorbed;

        if (absorbed > 0)
            SpawnNumber("-" + absorbed, BlockColor, playerAvatarTransform.position);

        if (incoming > 0)
        {
            playerHP = Mathf.Max(0, playerHP - incoming);
            SpawnNumber(incoming.ToString(), DamageColor, playerAvatarTransform.position);
        }

        // Optional: apply a status from the enemy's move ((this shi aint configured yet ongod)
        if (enemy.CurrentMove.appliesStatus && playerStatuses != null)
        {
            playerStatuses.Add(enemy.CurrentMove.statusType,
                               enemy.CurrentMove.statusStacks,
                               enemy.CurrentMove.statusDuration);
            SpawnNumber($"{enemy.CurrentMove.statusType} {enemy.CurrentMove.statusStacks}",
                        StatusColor, playerAvatarTransform.position);
        }

        UpdateHpDisplay();
        yield return new WaitForSeconds(0.8f);

        // End of enemy turn: tick enemy's own statuses
        if (enemyStatuses) enemyStatuses.TickDuration();

        enemy.AdvancePattern();

        if (playerHP <= 0) EndCombat(false);
    }

    public bool CanAfford(CardData card)
    {
        if (card == null) return false;
        return energy >= card.energyCost;
    }

    public void PlaySingleCard(CardView card)
    {
        if (State != CombatState.PlayerTurn) return;
        if (!playerHand.handViews.Contains(card)) return;
        if (!CanAfford(card.data)) return;

        playerHand.handViews.Remove(card);
        StartCoroutine(PlayCardSequenceThenCheckVictory(card));
    }

    IEnumerator PlayCardSequenceThenCheckVictory(CardView card)
    {
        yield return StartCoroutine(PlayCardSequence(card));
        if (enemy != null && enemy.currentHP <= 0 && State == CombatState.PlayerTurn)
            EndCombat(true);
    }

    IEnumerator PlayCardSequence(CardView card)
    {
        if (card == null) yield break;
        yield return StartCoroutine(card.LiftToScreen(GetFocusWorldPos()));
        ApplyCardEffect(card.data);
        if (card.data != null && !card.data.isSpoiled)
            playerHand.discardPile.Add(card.data);
        yield return new WaitForSeconds(0.35f);
        yield return StartCoroutine(card.FadeOut());
        Destroy(card.gameObject);
    }

    void ApplyCardEffect(CardData card)
    {
        energy = Mathf.Max(0, energy - card.energyCost);

        if (card.energyGain > 0)
        {
            energy += card.energyGain;
            SpawnNumber("+" + card.energyGain, EnergyColor, playerAvatarTransform.position);
        }

        // Base effect by type
        switch (card.cardType)
        {
            case CardType.Attack:
                if (enemy != null)
                {
                    int dmg = CalculateOutgoingDamage(card.value, playerStatuses, enemyStatuses);
                    enemy.currentHP = Mathf.Max(0, enemy.currentHP - dmg);
                    SpawnNumber(dmg.ToString(), DamageColor, enemyTransform.position);
                }
                break;

            case CardType.Defend:
                Block += card.value;
                SpawnNumber("+" + card.value, BlockColor, playerAvatarTransform.position);
                break;

            case CardType.Special:
                // No base effect relies entirely on the status block below
                break;
        }

        // Optional status layer works on ANY card type
        if (card.appliesStatus)
        {
            StatusManager target = card.statusTargetsEnemy ? enemyStatuses : playerStatuses;
            Transform targetTransform = card.statusTargetsEnemy ? enemyTransform : playerAvatarTransform;

            if (target != null)
            {
                target.Add(card.statusType, card.statusStacks, card.statusDuration);
                string dur = card.statusDuration < 0 ? "" : $" ({card.statusDuration})";
                SpawnNumber($"{card.statusType} {card.statusStacks}{dur}", StatusColor, targetTransform.position);
            }
        }
        if (card.drawCards > 0) // TO AVOID ANY WORST CASE SCENARIOSSS
            playerHand.DrawRandom(card.drawCards);

        UpdateHpDisplay();
        UpdateEnergyDisplay();
        RefreshCardPlayability();
    }

    int CalculateOutgoingDamage(int baseDamage, StatusManager attacker, StatusManager defender)
    {
        int dmg = baseDamage;
        if (attacker != null)
        {
            dmg += attacker.GetStacks(StatusType.Strength);
            dmg -= attacker.GetStacks(StatusType.Weak);
        }
        dmg = Mathf.Max(0, dmg);

        if (defender != null)
            dmg += defender.GetStacks(StatusType.Vulnerable);

        return Mathf.Max(0, dmg);
    }

    void EndCombat(bool victory)
    {
        if (State == CombatState.Victory || State == CombatState.Defeat) return;
        SetState(victory ? CombatState.Victory : CombatState.Defeat);
        if (endTurnButton) endTurnButton.interactable = false;
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = false;
        if (gameOverUI) gameOverUI.Show(victory);
    }

    void SpawnNumber(string text, Color color, Vector3 pos)
    {
        if (floatingNumberPrefab == null) return;
        Transform parent = numberParent;
        if (parent != null && !parent.gameObject.scene.IsValid())
        {
            Debug.LogWarning("SpawnNumber: numberParent is a prefab asset.");
            parent = null;
        }
        var fn = Instantiate(floatingNumberPrefab, parent);
        fn.Show(text, color, pos);
    }

    void UpdateHpDisplay()
    {
        if (playerHpText) playerHpText.text = $"{playerHP} / {playerMaxHP}";
        if (enemyHpText && enemy != null)
            enemyHpText.text = $"{enemy.currentHP} / {enemy.maxHP}";
        if (blockText) blockText.text = Block > 0 ? $"Block: {Block}" : "";
    }

    void UpdateEnergyDisplay()
    {
        if (energyText) energyText.text = $"{energy} / {energyMax}";
    }

    void RefreshCardPlayability()
    {
        foreach (var c in playerHand.handViews)
            if (c != null) c.SetPlayable(CanAfford(c.data));
    }

    Vector3 GetFocusWorldPos()
    {
        if (DragDropManager.Instance != null && DragDropManager.Instance.dragLayer != null)
            return DragDropManager.Instance.dragLayer.position;
        return Vector3.zero;
    }

    void SetState(CombatState s)
    {
        State = s;
        if (stateLabel) stateLabel.text = s.ToString();
    }
}