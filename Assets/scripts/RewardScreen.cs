using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardScreen : MonoBehaviour
{
    [Header("Equipment Pool (assign all possible items here)")]
    public EquipmentData[] equipmentPool;

    [Header("UI - Option 1")]
    public Button option1Button;
    public TMP_Text option1Name;
    public TMP_Text option1Desc;
    public Image option1Icon;

    [Header("UI - Option 2")]
    public Button option2Button;
    public TMP_Text option2Name;
    public TMP_Text option2Desc;
    public Image option2Icon;

    [Header("UI - Heal Option")]
    public Button healButton;
    public TMP_Text healText;
    public int healAmount = 5;

    EquipmentData reward1;
    EquipmentData reward2;

    void Start()
    {
        PickRewards();
        SetupUI();
    }

    void PickRewards()
    {
        // Create a temporary list to draw from
        var pool = new List<EquipmentData>();

        // Filter the pool: Don't add items the player already has equipped
        foreach (var eq in equipmentPool)
        {
            if (RunState.Instance != null)
            {
                // If the item is in the Arm slot OR Torso slot, skip it
                if (eq == RunState.Instance.armEquipment || eq == RunState.Instance.torsoEquipment)
                    continue;
            }
            pool.Add(eq);
        }

        // Pick Reward 1
        if (pool.Count > 0)
        {
            int i1 = Random.Range(0, pool.Count);
            reward1 = pool[i1];
            pool.RemoveAt(i1); // Remove it so we don't pick it again for Reward 2
        }

        // Pick Reward 2
        if (pool.Count > 0)
        {
            int i2 = Random.Range(0, pool.Count);
            reward2 = pool[i2];
        }
    }

    void SetupUI()
    {
        // Setup Option 1
        if (reward1 != null)
        {
            option1Name.text = reward1.equipmentName;
            option1Desc.text = reward1.description;
            if (option1Icon) { option1Icon.sprite = reward1.icon; option1Icon.enabled = true; }
            option1Button.onClick.AddListener(() => ClaimEquipment(reward1));
        }
        else
        {
            option1Button.gameObject.SetActive(false);
        }

        // Setup Option 2
        if (reward2 != null)
        {
            option2Name.text = reward2.equipmentName;
            option2Desc.text = reward2.description;
            if (option2Icon) { option2Icon.sprite = reward2.icon; option2Icon.enabled = true; }
            option2Button.onClick.AddListener(() => ClaimEquipment(reward2));
        }
        else
        {
            option2Button.gameObject.SetActive(false);
        }

        // Setup Heal Option
        int maxHP = RunState.Instance.GetMaxHP();
        int currentHP = RunState.Instance.playerHP;
        int healedHP = Mathf.Min(currentHP + healAmount, maxHP);

        // Show the conversion
        healText.text = $"Heal {healAmount} HP\n({currentHP} -> {healedHP})";
        healButton.onClick.AddListener(ClaimHeal);

        // If player is already full HP, disable the button
        if (currentHP >= maxHP)
        {
            healButton.interactable = false;
            healText.text = $"Full HP ({currentHP})";
        }
    }

    void ClaimEquipment(EquipmentData eq)
    {
        Debug.Log($"Player claimed equipment: {eq.equipmentName}");
        RunState.Instance.Equip(eq);
        FinishReward();
    }

    void ClaimHeal()
    {
        Debug.Log($"Player healed for {healAmount} HP.");
        int newHP = RunState.Instance.playerHP + healAmount;
        RunState.Instance.playerHP = Mathf.Min(newHP, RunState.Instance.GetMaxHP());
        FinishReward();
    }

    void FinishReward()
    {
        SceneFlow.LoadMap();
    }
}