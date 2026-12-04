using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ReposeScreen : MonoBehaviour
{
    [Header("UI Elements")]
    public Button healButton;
    public Button upgradeButton;
    public TMP_Text healText;
    public TMP_Text upgradeText;

    [Header("Upgrade Pool")]
    public CardData basicAttack;
    public CardData upgradedAttack;
    public CardData basicDefend;
    public CardData upgradedDefend;
    public CardData basicSpecial;
    public CardData upgradedSpecial;

    // We store the randomly chosen card here so we can apply it when they click
    int chosenDeckIndex = -1;
    CardData chosenUpgradeCard = null;

    void Start()
    {
        // --- 1. SETUP HEAL ---
        int maxHP = RunState.Instance.GetMaxHP();
        int currentHP = RunState.Instance.playerHP;
        int healAmount = Mathf.RoundToInt(maxHP * 0.3f); // Heal 30%
        int healedHP = Mathf.Min(currentHP + healAmount, maxHP);

        healText.text = $"Rest\nHP: {currentHP} -> {healedHP}";
        healButton.onClick.AddListener(OnHeal);

        if (currentHP >= maxHP)
        {
            healButton.interactable = false;
            healText.text = $"Rest\n(Full HP: {currentHP})";
        }

        // --- 2. SETUP UPGRADE ---
        // Find all upgradable cards in the deck
        List<int> upgradableIndices = new List<int>();
        for (int i = 0; i < RunState.Instance.baseDeck.Count; i++)
        {
            CardData card = RunState.Instance.baseDeck[i];
            if (card == basicAttack || card == basicDefend || card == basicSpecial)
            {
                upgradableIndices.Add(i);
            }
        }

        if (upgradableIndices.Count > 0)
        {
            // Pick a random card from the available upgradable cards
            int randomIndex = Random.Range(0, upgradableIndices.Count);
            chosenDeckIndex = upgradableIndices[randomIndex];

            CardData cardToUpgrade = RunState.Instance.baseDeck[chosenDeckIndex];

            if (cardToUpgrade == basicAttack) chosenUpgradeCard = upgradedAttack;
            else if (cardToUpgrade == basicDefend) chosenUpgradeCard = upgradedDefend;
            else if (cardToUpgrade == basicSpecial) chosenUpgradeCard = upgradedSpecial;

            // Show the player exactly what is being upgraded
            upgradeText.text = $"Upgrade\n{cardToUpgrade.cardName} -> {chosenUpgradeCard.cardName}";
            upgradeButton.onClick.AddListener(OnUpgrade);
        }
        else
        {
            // No basic cards left to upgrade
            upgradeButton.interactable = false;
            upgradeText.text = "Upgrade\n(No basic cards left)";
        }
    }

    void OnHeal()
    {
        int healAmount = Mathf.RoundToInt(RunState.Instance.GetMaxHP() * 0.3f);
        RunState.Instance.playerHP = Mathf.Min(RunState.Instance.playerHP + healAmount, RunState.Instance.GetMaxHP());
        Debug.Log($"Healed for {healAmount}. HP is now {RunState.Instance.playerHP}");
        FinishRepose();
    }

    void OnUpgrade()
    {
        if (chosenDeckIndex != -1 && chosenUpgradeCard != null)
        {
            // Swap the basic card for the upgraded card in RunState
            RunState.Instance.baseDeck[chosenDeckIndex] = chosenUpgradeCard;
            Debug.Log($"Upgraded card at index {chosenDeckIndex} to {chosenUpgradeCard.cardName}!");
        }

        FinishRepose();
    }

    void FinishRepose()
    {
        RunState.Instance.currentMapNode++;
        RunState.Instance.nodesCompleted++;
        SceneFlow.LoadMap();
    }
}