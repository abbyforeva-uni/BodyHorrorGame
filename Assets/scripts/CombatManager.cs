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

    [Header("Stats")]
    public int playerHP = 30;
    public int playerMaxHP = 30;
    public int enemyHP = 40;
    public int enemyMaxHP = 40;
    public int enemyAttackDamage = 5;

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

    IEnumerator SetupRoutine()
    {
        SetState(CombatState.Setup);
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = false;
        playerHand.Initialize();                                  // REALLY IMPORTANTTTTT
        yield return null;
        StartPlayerTurn();
    }

    void StartPlayerTurn()
    {
        SetState(CombatState.PlayerTurn);
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = true;
        if (endTurnButton) endTurnButton.interactable = true;
        Block = 0;
        playerHand.ClearHand();
        playerHand.DrawRandom(3);
        UpdateHpDisplay();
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
            if (enemyHP <= 0) break;
            playerHand.handViews.Remove(card);   //KEEP THIS IN MIND IF IT BRICKS
            yield return StartCoroutine(PlayCardSequence(card));
            yield return new WaitForSeconds(0.1f);
        }

        UpdateHpDisplay();
        yield return new WaitForSeconds(0.2f);

        if (enemyHP <= 0) { EndCombat(true); yield break; }

        yield return StartCoroutine(EnemyTurnRoutine());

        if (playerHP <= 0) { EndCombat(false); yield break; }

        StartPlayerTurn();
    }

    IEnumerator EnemyTurnRoutine()
    {
        SetState(CombatState.EnemyTurn);
        yield return new WaitForSeconds(0.3f);

        int incoming = enemyAttackDamage;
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

        if (playerHP <= 0) EndCombat(false);
    }

    public void PlaySingleCard(CardView card)
    {
        if (State != CombatState.PlayerTurn) return;
        if (!playerHand.handViews.Contains(card)) return;

        playerHand.handViews.Remove(card);   // HOPEFULLY WORKS ??!?!?!?!?
        StartCoroutine(PlayCardSequenceThenCheckVictory(card));
    }
    IEnumerator PlayCardSequenceThenCheckVictory(CardView card)
    {
        yield return StartCoroutine(PlayCardSequence(card));
        if (enemyHP <= 0 && State == CombatState.PlayerTurn)
            EndCombat(true);
    }
    IEnumerator PlayCardSequence(CardView card)
    {
        if (card == null) yield break;

        yield return StartCoroutine(card.LiftToScreen(GetFocusWorldPos()));
        ApplyCardEffect(card.data);
        if (card.data != null) playerHand.discardPile.Add(card.data);  // DONT FORGET
        yield return new WaitForSeconds(0.35f);
        yield return StartCoroutine(card.FadeOut());
        Destroy(card.gameObject);
    }
    Vector3 GetFocusWorldPos()
    {
        if (DragDropManager.Instance != null && DragDropManager.Instance.dragLayer != null)
            return DragDropManager.Instance.dragLayer.position;
        return Vector3.zero;
    }

    void ApplyCardEffect(CardData card)
    {
        switch (card.cardType)
        {
            case CardType.Attack:
                enemyHP = Mathf.Max(0, enemyHP - card.value);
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
    }

    void EndCombat(bool victory)
    {
        if (State == CombatState.Victory || State == CombatState.Defeat) return; // second reminder plzzz abby
        SetState(victory ? CombatState.Victory : CombatState.Defeat);
        if (endTurnButton) endTurnButton.interactable = false;
        if (DragDropManager.Instance) DragDropManager.Instance.CanInteract = false;
        if (gameOverUI) gameOverUI.Show(victory);
    }

    void SpawnNumber(string text, Color color, Vector3 pos)
    {
        if (floatingNumberPrefab == null || numberParent == null) return;
        var fn = Instantiate(floatingNumberPrefab, numberParent);
        fn.Show(text, color, pos);
    }

    void UpdateHpDisplay()
    {
        if (playerHpText) playerHpText.text = $"{playerHP} / {playerMaxHP}";
        if (enemyHpText) enemyHpText.text = $"{enemyHP} / {enemyMaxHP}";
        if (blockText) blockText.text = Block > 0 ? $"Block: {Block}" : "";
    }

    void SetState(CombatState s)
    {
        State = s;
        if (stateLabel) stateLabel.text = s.ToString();
    }
}