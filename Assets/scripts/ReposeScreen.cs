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

    void Start()
    {
        int healAmount = Mathf.RoundToInt(RunState.Instance.GetMaxHP() * 0.3f); // Heal 30%
        healText.text = $"Rest\nHeal {healAmount} HP";
        upgradeText.text = "Upgrade\nImprove a basic card";

        healButton.onClick.AddListener(OnHeal);
        upgradeButton.onClick.AddListener(OnUpgrade);

        // Disable heal if at full HP
        if (RunState.Instance.playerHP >= RunState.Instance.GetMaxHP())
        {
            healButton.interactable = false;
            healText.text = "Rest\n(Full HP)";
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
        // Find the first basic Attack in the deck and upgrade it
        bool upgradedSomething = false;

        for (int i = 0; i < RunState.Instance.baseDeck.Count; i++)
        {
            if (RunState.Instance.baseDeck[i] == basicAttack)
            {
                RunState.Instance.baseDeck[i] = upgradedAttack;
                upgradedSomething = true;
                Debug.Log("Upgraded an Attack card!");
                break;
            }
            else if (RunState.Instance.baseDeck[i] == basicDefend)
            {
                RunState.Instance.baseDeck[i] = upgradedDefend;
                upgradedSomething = true;
                Debug.Log("Upgraded a Defend card!");
                break;
            }
        }

        if (!upgradedSomething)
        {
            Debug.Log("No basic cards left to upgrade!");
        }

        FinishRepose();
    }

    void FinishRepose()
    {
        // Move to the next node before loading map
        RunState.Instance.currentMapNode++;
        RunState.Instance.nodesCompleted++;
        SceneFlow.LoadMap();
    }
}