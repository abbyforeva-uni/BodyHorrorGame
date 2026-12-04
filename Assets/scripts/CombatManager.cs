using System.Collections;
using System.Collections.Generic;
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
    public List<EnemyData> enemiesByNode;

    [Header("Player (seeded from RunState at Start)")]
    public int playerHP = 30;
    public int playerMaxHP = 30;

    [Header("Rules")]
    public int cardsDrawnPerTurn = 3;

    [Header("Energy")]
    public int energyMax = 2;
    public int energy = 2;



    public CombatState State { get; private set; }
    public int Block { get; private set; }

    static readonly Color DamageColor = new Color(0.9f, 0.2f, 0.2f);
    static readonly Color BlockColor = new Color(0.3f, 0.6f, 1f);
    static readonly Color StatusColor = new Color(0.9f, 0.6f, 0.2f);
    static readonly Color EnergyColor = new Color(1f, 0.85f, 0.2f);

    void Awake() { Instance = this; }

    void Start()
    {
        // Seed from RunState
        if (RunState.Instance != null)
        {
            playerHP = RunState.Instance.playerHP;
            playerMaxHP = RunState.Instance.GetMaxHP();
        }

        if (endTurnButton) endTurnButton.onClick.AddListener(OnEndTurnPressed);
        UpdateHpDisplay();
        UpdateEnergyDisplay();
        StartCoroutine(SetupRoutine());
    }

    IEnumerator SetupRoutine()
    {
        SetState(CombatState.Setup);
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = false;

        playerHand.Initialize();
        
        // --- ENEMY LOADING LOGIC ---
        if (enemy != null)
        {
            int node = 0;
            if (RunState.Instance != null) node = RunState.Instance.currentMapNode;
            
            if (enemiesByNode != null && enemiesByNode.Count > 0)
            {
                // Clamp prevents errors if we run out of nodes
                int safeIndex = Mathf.Clamp(node, 0, enemiesByNode.Count - 1);
                enemy.Initialize(enemiesByNode[safeIndex]);
                Debug.Log($"<color=green>[COMBAT]</color> Loaded enemy for Node {safeIndex}");
            }
            else
            {
                enemy.ResetPattern(); // Fallback
                Debug.LogWarning("[COMBAT] Enemies By Node list is empty! Using placeholder.");
            }
        }
        // ---------------------------

        if (playerStatuses) playerStatuses.ClearAll();
        if (enemyStatuses) enemyStatuses.ClearAll();

        // Per-combat equipment effects
        if (RunState.Instance != null)
        {
            Block = GetEquipmentStartingBlock();
            ApplyEquipmentStartingStatuses();
            int eBonus = GetEquipmentEnergyBonus();
            if (eBonus != 0) energyMax += eBonus;
        }

        UpdateHpDisplay();
        UpdateEnergyDisplay();
        yield return null;
        StartPlayerTurn();
    }

    int GetEquipmentStartingBlock()
    {
        int b = 0;
        if (RunState.Instance.armEquipment != null) b += RunState.Instance.armEquipment.startingBlock;
        if (RunState.Instance.torsoEquipment != null) b += RunState.Instance.torsoEquipment.startingBlock;
        return b;
    }

    int GetEquipmentEnergyBonus()
    {
        int e = 0;
        if (RunState.Instance.armEquipment != null) e += RunState.Instance.armEquipment.bonusEnergy;
        if (RunState.Instance.torsoEquipment != null) e += RunState.Instance.torsoEquipment.bonusEnergy;
        return e;
    }

    void ApplyEquipmentStartingStatuses()
    {
        if (playerStatuses == null || RunState.Instance == null) return;
        ApplyFromEquipment(RunState.Instance.armEquipment);
        ApplyFromEquipment(RunState.Instance.torsoEquipment);
    }

    void ApplyFromEquipment(EquipmentData item)
    {
        if (item == null || item.startingStatuses == null) return;
        foreach (var s in item.startingStatuses)
            playerStatuses.Add(s.type, s.stacks, s.duration);
    }

    void StartPlayerTurn()
    {
        SetState(CombatState.PlayerTurn);
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = true;
        if (endTurnButton) endTurnButton.interactable = true;

        // 1. Reset Block and update UI IMMEDIATELY
        if (firstTurnCompleted)
        {
            Block = 0;
            UpdateHpDisplay(); // <--- Snap UI to 0 instantly
        }
        firstTurnCompleted = true;

        energy = energyMax;
        playerHand.ClearHand();
        playerHand.DrawRandom(cardsDrawnPerTurn);

        UpdateHpDisplay();
        UpdateEnergyDisplay();
        RefreshCardPlayability();
        if (enemy) enemy.UpdateIntentDisplay();
    }
    bool firstTurnCompleted = false;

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

        if (playerStatuses) playerStatuses.TickDuration();

        // 4. Run Enemy Turn
        yield return StartCoroutine(EnemyTurnRoutine());

        if (playerHP <= 0) { EndCombat(false); yield break; }

        // 5. Start Player Turn (ONLY CALLED HERE)
        StartPlayerTurn();
    }

    IEnumerator EnemyTurnRoutine()
    {
        SetState(CombatState.EnemyTurn);
        yield return new WaitForSeconds(0.3f);

        if (enemy == null || enemy.CurrentMove == null)
        {
            enemy?.AdvancePattern();
            yield break;
        }

        // 1. RESET ENEMY BLOCK AND UI IMMEDIATELY
        enemy.currentBlock = 0;
        enemy.UpdateBlockDisplay(); // <--- Snap enemy UI to blank instantly

        // 2. APPLY DEFEND
        if (enemy.CurrentMove.blockGain > 0)
        {
            enemy.currentBlock += enemy.CurrentMove.blockGain;
            enemy.UpdateBlockDisplay();
            SpawnNumber("+" + enemy.CurrentMove.blockGain, BlockColor, enemyTransform.position);
            yield return new WaitForSeconds(0.4f);
        }

        // 3. DEAL DAMAGE
        int dmg = CalculateOutgoingDamage(enemy.CurrentMove.damage, enemyStatuses, playerStatuses);
        int absorbed = Mathf.Min(Block, dmg);
        Block -= absorbed;
        dmg -= absorbed;

        if (absorbed > 0)
        {
            SpawnNumber("-" + absorbed, BlockColor, playerAvatarTransform.position);
            UpdateHpDisplay(); // <--- Snap Player UI if block absorbs damage
        }

        if (dmg > 0)
        {
            playerHP = Mathf.Max(0, playerHP - dmg);
            SpawnNumber(dmg.ToString(), DamageColor, playerAvatarTransform.position);
            UpdateHpDisplay();
        }

        // 4. APPLY STATUS (CHECKS IF IT TARGETS SELF OR PLAYER)
        if (enemy.CurrentMove.appliesStatus)
        {
            if (enemy.CurrentMove.statusTargetsSelf)
            {
                if (enemyStatuses != null)
                {
                    enemyStatuses.Add(enemy.CurrentMove.statusType, enemy.CurrentMove.statusStacks, enemy.CurrentMove.statusDuration);
                    SpawnNumber($"{enemy.CurrentMove.statusType} {enemy.CurrentMove.statusStacks}", StatusColor, enemyTransform.position);
                }
            }
            else
            {
                if (playerStatuses != null)
                {
                    playerStatuses.Add(enemy.CurrentMove.statusType, enemy.CurrentMove.statusStacks, enemy.CurrentMove.statusDuration);
                    SpawnNumber($"{enemy.CurrentMove.statusType} {enemy.CurrentMove.statusStacks}", StatusColor, playerAvatarTransform.position);
                }
            }
        }

        UpdateHpDisplay();
        yield return new WaitForSeconds(0.8f);

        if (enemyStatuses) enemyStatuses.TickDuration();
        enemy.AdvancePattern();

        if (playerHP <= 0) EndCombat(false);
    }

    public bool CanAfford(CardData card) => card != null && energy >= card.energyCost;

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
        if (enemy != null && enemy.currentHP <= 0 && State == CombatState.PlayerTurn) EndCombat(true);
    }

    IEnumerator PlayCardSequence(CardView card)
    {
        if (card == null) yield break;
        yield return StartCoroutine(card.LiftToScreen(GetFocusWorldPos()));
        ApplyCardEffect(card.data);
        if (card.data != null && !card.data.isSpoiled) playerHand.discardPile.Add(card.data);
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

        // --- NEW: CALCULATE TOTAL DAMAGE AND BLOCK ---
        int damageToDeal = card.extraDamage;
        int blockToGain = card.extraBlock;

        // Add the base 'value' depending on what the card is labeled as
        if (card.cardType == CardType.Attack) damageToDeal += card.value;
        if (card.cardType == CardType.Defend) blockToGain += card.value;

        // 1. APPLY BLOCK
        if (blockToGain > 0)
        {
            Block += blockToGain;
            SpawnNumber("+" + blockToGain, BlockColor, playerAvatarTransform.position);
            UpdateHpDisplay(); // <--- Snap Player UI to the new block instantly
        }

        // 2. DEAL DAMAGE
        if (damageToDeal > 0 && enemy != null)
        {
            int dmg = CalculateOutgoingDamage(damageToDeal, playerStatuses, enemyStatuses);

            int absorbed = Mathf.Min(enemy.currentBlock, dmg);
            enemy.currentBlock -= absorbed;
            dmg -= absorbed;
            enemy.UpdateBlockDisplay(); // <--- Snap Enemy UI to the new lower block instantly

            if (absorbed > 0)
                SpawnNumber("-" + absorbed, BlockColor, enemyTransform.position);

            if (dmg > 0)
            {
                enemy.currentHP = Mathf.Max(0, enemy.currentHP - dmg);
                SpawnNumber(dmg.ToString(), DamageColor, enemyTransform.position);
            }
        }
        // ---------------------------------------------

        if (card.appliesStatus)
        {
            StatusManager target = card.statusTargetsEnemy ? enemyStatuses : playerStatuses;
            Transform targetT = card.statusTargetsEnemy ? enemyTransform : playerAvatarTransform;
            if (target != null)
            {
                target.Add(card.statusType, card.statusStacks, card.statusDuration);
                string dur = card.statusDuration < 0 ? "" : $" ({card.statusDuration})";
                SpawnNumber($"{card.statusType} {card.statusStacks}{dur}", StatusColor, targetT.position);
            }
        }

        if (card.drawCards > 0) playerHand.DrawRandom(card.drawCards);

        UpdateHpDisplay();
        UpdateEnergyDisplay();
        RefreshCardPlayability();
    }

    int CalculateOutgoingDamage(int baseDamage, StatusManager attacker, StatusManager defender)
    {
        // If it's a 0-damage move (like a pure Defend or Status move), it stays 0.
        if (baseDamage <= 0) return 0;

        int dmg = baseDamage;

        // Apply Strength and Weak
        if (attacker != null)
        {
            dmg += attacker.GetStacks(StatusType.Strength);
            dmg -= attacker.GetStacks(StatusType.Weak);
        }

        // NEW: Force minimum of 1 damage AFTER Strength/Weak
        dmg = Mathf.Max(1, dmg);

        // Apply Vulnerable (which only increases damage, so it won't go below 1)
        if (defender != null)
            dmg += defender.GetStacks(StatusType.Vulnerable);

        return dmg;
    }

    void EndCombat(bool victory)
    {
        if (State == CombatState.Victory || State == CombatState.Defeat) return;
        SetState(victory ? CombatState.Victory : CombatState.Defeat);

        if (RunState.Instance != null) RunState.Instance.playerHP = playerHP;

        if (endTurnButton) endTurnButton.interactable = false;
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = false;

        // Pass the boss status to the GameOverUI
        bool isBossFight = enemy != null && enemy.isBoss;
        if (gameOverUI) gameOverUI.Show(victory, isBossFight);
    }

    void SpawnNumber(string text, Color color, Vector3 pos)
    {
        if (floatingNumberPrefab == null) return;
        Transform parent = numberParent;
        if (parent != null && !parent.gameObject.scene.IsValid()) parent = null;
        var fn = Instantiate(floatingNumberPrefab, parent);
        fn.Show(text, color, pos);
    }

    void UpdateHpDisplay()
    {
        if (playerHpText) playerHpText.text = $"{playerHP} / {playerMaxHP}";
        if (enemyHpText && enemy != null) enemyHpText.text = $"{enemy.currentHP} / {enemy.maxHP}";
        if (blockText) blockText.text = Block > 0 ? $"Block: {Block}" : "";
    }

    void UpdateEnergyDisplay()
    {
        if (energyText) energyText.text = $"{energy} / {energyMax}";
    }

    void RefreshCardPlayability()
    {
        foreach (var c in playerHand.handViews) if (c != null) c.SetPlayable(CanAfford(c.data));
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