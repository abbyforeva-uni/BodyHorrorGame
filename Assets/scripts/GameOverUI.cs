using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [Header("Main UI")]
    public TMP_Text titleText;
    public Button actionButton;
    public TMP_Text actionLabel;

    [Header("Boss Win Summary (Leave empty for normal fights)")]
    public GameObject summaryPanel;
    public TMP_Text finalHpText;
    public TMP_Text equipmentText;
    public RectTransform cardsGrid;
    public CardView cardDisplayPrefab;

    bool victory;
    bool isBossFight;

    public void Show(bool win, bool isBoss)
    {
        victory = win;
        isBossFight = isBoss;
        gameObject.SetActive(true);

        if (actionButton)
        {
            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(OnAction);
        }

        if (titleText)
        {
            if (win && isBoss)
            {
                titleText.text = "Run Complete!";
                titleText.color = new Color(1f, 0.9f, 0.3f); // Gold
            }
            else if (win)
            {
                titleText.text = "Victory";
                titleText.color = new Color(1f, 0.9f, 0.3f);
            }
            else
            {
                titleText.text = "Game Over";
                titleText.color = new Color(0.9f, 0.2f, 0.2f); // Red
            }
        }

        if (actionLabel)
        {
            actionLabel.text = (win && !isBoss) ? "Continue" : "Return to Start";
        }

        // NEW: Show the summary panel ONLY if we beat the boss
        if (summaryPanel)
        {
            if (win && isBoss)
            {
                summaryPanel.SetActive(true);
                PopulateSummary();
            }
            else
            {
                summaryPanel.SetActive(false);
            }
        }
    }

    void PopulateSummary()
    {
        if (RunState.Instance == null) return;

        // 1. Show Final HP
        if (finalHpText)
            finalHpText.text = $"Final HP: {RunState.Instance.playerHP} / {RunState.Instance.GetMaxHP()}";

        // 2. Show Equipment
        if (equipmentText)
        {
            string armName = RunState.Instance.armEquipment != null ? RunState.Instance.armEquipment.equipmentName : "None";
            string torsoName = RunState.Instance.torsoEquipment != null ? RunState.Instance.torsoEquipment.equipmentName : "None";
            equipmentText.text = $"Equipment:\nArm: {armName}\nTorso: {torsoName}";
        }

        // 3. Spawn all the cards visually
        if (cardsGrid != null && cardDisplayPrefab != null)
        {
            // Clear old cards
            for (int i = cardsGrid.childCount - 1; i >= 0; i--)
                DestroyImmediate(cardsGrid.GetChild(i).gameObject);

            // Get the player's final deck
            var deck = RunState.Instance.GetEffectiveDeck();

            foreach (var data in deck)
            {
                CardView view = Instantiate(cardDisplayPrefab, cardsGrid);
                view.Setup(data);
                view.enabled = false; // Make them non-interactable

                CanvasGroup cg = view.GetComponent<CanvasGroup>();
                if (cg) { cg.interactable = false; cg.blocksRaycasts = false; }
            }
        }
    }

    void OnAction()
    {
        if (victory && !isBossFight)
        {
            if (RunState.Instance != null)
            {
                RunState.Instance.currentMapNode++;
                RunState.Instance.nodesCompleted++;
            }
            SceneFlow.LoadReward();
        }
        else
        {
            if (RunState.Instance != null) RunState.Instance.ResetForNewRun();
            SceneFlow.LoadStart();
        }
    }
}