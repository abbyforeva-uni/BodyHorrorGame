using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum CombatState { Setup, PlayerTurn, Resolving, EnemyTurn, Victory, Defeat }

public class CombatManager : MonoBehaviour
{
    [Header("Scene refs")]
    public PlayerHand playerHand;
    public Button endTurnButton;
    public RectTransform playZone;
    public FloatingNumber floatingNumberPrefab;
    public Transform numberParent;
    public Transform enemyTransform;
    public Transform playerAvatarTransform;
    public TMP_Text stateLabel;
    public GameOverUI gameOverUI;


    [Header("HP Display")]
    public TMP_Text playerHpText;
    public TMP_Text enemyHpText;
    public Image playerHpBar;
    public Image enemyHpBar;

    [Header("Enemy (stub)")]
    public int enemyHP = 40;
    public int enemyMaxHP = 40;
    public int enemyAttackDamage = 5;

    [Header("Player (stub)")]
    public int playerHP = 30;
    public int playerMaxHP = 30;

    [Header("Damage and shi")]
    public int block = 0;
    public TMP_Text blockText;
    static readonly Color DamageColor = new Color(0.9f, 0.2f, 0.2f);
    static readonly Color BlockColor = new Color(0.3f, 0.6f, 1f);
    static readonly Color HealColor = new Color(0.3f, 0.9f, 0.3f);


    public CombatState State { get; private set; }

    void Start()
    {
        endTurnButton.onClick.AddListener(OnEndTurnPressed);
        UpdateHpDisplay();
        StartCoroutine(SetupRoutine());
    }

    IEnumerator SetupRoutine()
    {
        SetState(CombatState.Setup);
        DragDropManager.Instance.CanInteract = false;
        yield return null;
        StartPlayerTurn();
    }

    void StartPlayerTurn()
    {
        SetState(CombatState.PlayerTurn);
        DragDropManager.Instance.CanInteract = true;
        endTurnButton.interactable = true;
        block = 0;                                    // ← I THINK THIS REPLACES BLOCK BUT ITS TOO SIMPLE OF A LINE OF A CODE ???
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
        endTurnButton.interactable = false;
        DragDropManager.Instance.CanInteract = false;

        var selected = playerHand.GetSelectedCards();
        foreach (var card in selected)
        {
            ApplyCardEffect(card.data);
            yield return new WaitForSeconds(0.15f);
        }

        playerHand.DiscardAllSelected();
        UpdateHpDisplay();
        yield return new WaitForSeconds(0.5f);

        if (enemyHP <= 0) { SetState(CombatState.Victory); yield break; }

        yield return StartCoroutine(EnemyTurnRoutine());

        if (playerHP <= 0) { SetState(CombatState.Defeat); yield break; }

        StartPlayerTurn();
    }

    IEnumerator EnemyTurnRoutine()
    {
        SetState(CombatState.EnemyTurn);
        yield return new WaitForSeconds(0.3f);

        int incoming = enemyAttackDamage;
        int absorbed = Mathf.Min(block, incoming);
        block -= absorbed;
        incoming -= absorbed;

        if (absorbed > 0)
            SpawnNumber("-" + absorbed, BlockColor, playerAvatarTransform.position);

        if (incoming > 0)
        {
            playerHP -= incoming;
            if (playerHP < 0) playerHP = 0;
            SpawnNumber(incoming.ToString(), DamageColor, playerAvatarTransform.position);
        }

        UpdateHpDisplay();
        yield return new WaitForSeconds(0.8f);

        if (playerHP <= 0) { SetState(CombatState.Defeat); yield break; }

        StartPlayerTurn();
    }

    void SpawnNumber(string text, Color color, Vector3 worldPos)
    {
        var fn = Instantiate(floatingNumberPrefab, numberParent);
        fn.Show(text, color, worldPos);
    }

    void UpdateHpDisplay()
    {
        if (playerHpText) playerHpText.text = $"{playerHP} / {playerMaxHP}";
        if (enemyHpText) enemyHpText.text = $"{enemyHP} / {enemyMaxHP}";
        if (blockText) blockText.text = block > 0 ? $"Block: {block}" : "";
        if (playerHpBar) playerHpBar.fillAmount = (float)playerHP / playerMaxHP;
        if (enemyHpBar) enemyHpBar.fillAmount = (float)enemyHP / enemyMaxHP;
    }

    void SetState(CombatState s)
    {
        State = s;
        if (stateLabel) stateLabel.text = s.ToString();

        if (s == CombatState.Victory && gameOverUI != null)
            gameOverUI.Show(true);
        else if (s == CombatState.Defeat && gameOverUI != null)
            gameOverUI.Show(false);
    }
    public void ApplyCardEffect(CardData card)
    {
        switch (card.cardType)
        {
            case CardType.Attack:
                enemyHP -= card.value;
                if (enemyHP < 0) enemyHP = 0;
                SpawnNumber(card.value.ToString(), DamageColor, enemyTransform.position);
                break;

            case CardType.Defend:
                block += card.value;
                SpawnNumber("+" + card.value, BlockColor, playerAvatarTransform.position);
                break;

            case CardType.Special:
                // not implemented yet — placeholder
                SpawnNumber("?", Color.gray, playerAvatarTransform.position);
                break;
        }
        UpdateHpDisplay();
    }
    public void PlaySingleCard(CardView card)
    {
        if (State != CombatState.PlayerTurn) return;
        if (!playerHand.handViews.Contains(card)) return;

        ApplyCardEffect(card.data);

        playerHand.handViews.Remove(card);
        Destroy(card.gameObject);

        if (enemyHP <= 0)
            SetState(CombatState.Victory);
    }
}