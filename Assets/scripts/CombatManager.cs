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
    public GameOverUI gameOverUI;
    public TMP_Text stateLabel;

    [Header("Energy")]
    public int energyMax = 2;
    public int energy = 2;
    public TMP_Text energyText;

    [Header("Enemy")]
    public EnemyController enemy;

    [Header("Player stats")]
    public int playerHP = 30;
    public int playerMaxHP = 30;

    public CombatState State { get; private set; }
    public int Block { get; private set; }

    static readonly Color DamageColor = new Color(0.9f, 0.2f, 0.2f);
    static readonly Color BlockColor = new Color(0.3f, 0.6f, 1f);

    void Awake() { Instance = this; }

    void Start()
    {
        if (endTurnButton) endTurnButton.onClick.AddListener(OnEndTurnPressed);
        UpdateHpDisplay();
        StartCoroutine(SetupRoutine());
    }

    public bool CanAfford(CardData card)
    {
        if (card == null) return false;
        return energy >= card.energyCost;
    }

    IEnumerator SetupRoutine()
    {
        SetState(CombatState.Setup);
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = false;
        playerHand.Initialize();
        if (enemy) enemy.ResetPattern();
        UpdateHpDisplay();
        yield return null;
        StartPlayerTurn();
    }

    void StartPlayerTurn()
    {
        SetState(CombatState.PlayerTurn);
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = true;
        if (endTurnButton) endTurnButton.interactable = true;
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
            if (!CanAfford(card.data)) continue;                  // more rail gaurds
            playerHand.handViews.Remove(card);
            yield return StartCoroutine(PlayCardSequence(card));
            yield return new WaitForSeconds(0.1f);
        }

        UpdateHpDisplay();
        yield return new WaitForSeconds(0.2f);

        if (enemy != null && enemy.currentHP <= 0) { EndCombat(true); yield break; }

        yield return StartCoroutine(EnemyTurnRoutine());

        if (playerHP <= 0) { EndCombat(false); yield break; }

        StartPlayerTurn();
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

        int incoming = enemy.CurrentMove.damage;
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

        UpdateHpDisplay();
        yield return new WaitForSeconds(0.8f);

        enemy.AdvancePattern();

        if (playerHP <= 0) EndCombat(false);
    }

    public void PlaySingleCard(CardView card)
    {
        if (State != CombatState.PlayerTurn) return;
        if (!playerHand.handViews.Contains(card)) return;
        if (!CanAfford(card.data)) return;                    // more safegaurds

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
        if (card.data != null) playerHand.discardPile.Add(card.data);
        yield return new WaitForSeconds(0.35f);
        yield return StartCoroutine(card.FadeOut());
        Destroy(card.gameObject);
    }

    void ApplyCardEffect(CardData card)
    {
        energy = Mathf.Max(0, energy - card.energyCost);     //energy stuff i think works

        switch (card.cardType)
        {
            case CardType.Attack:
                if (enemy != null)
                    enemy.currentHP = Mathf.Max(0, enemy.currentHP - card.value);
                SpawnNumber(card.value.ToString(), DamageColor, enemyTransform.position);
                break;
            case CardType.Defend:
                Block += card.value;
                SpawnNumber("+" + card.value, BlockColor, playerAvatarTransform.position);
                break;
            case CardType.Special:
                SpawnNumber("?", Color.gray, playerAvatarTransform.position);
                break;
        }
        UpdateHpDisplay();
        UpdateEnergyDisplay();                             
        RefreshCardPlayability();                           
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
            Debug.LogWarning("SpawnNumber: numberParent is a prefab asset. Reassign to ScreenCanvas.");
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