using System.Collections.Generic;
using UnityEngine;

public class RunState : MonoBehaviour
{
    static RunState instance;
    public static RunState Instance
    {
        get
        {
            if (instance == null)
            {
                var go = new GameObject("RunState");
                instance = go.AddComponent<RunState>();
                Debug.LogWarning("RunState: auto-created with default config. Configure a Start scene for a proper run.");
            }
            return instance;
        }
    }

    [Header("Starting Config (set in Start scene)")]
    public int startingMaxHP = 30;
    public int baseEnergy = 2;
    public List<CardData> startingDeck = new List<CardData>();

    [Header("Starting Equipment (for demo/testing)")]
    public EquipmentData testArm;
    public EquipmentData testTorso;

    [Header("Runtime State (read-only)")]
    public int playerHP = 30;
    public int playerMaxHP = 30;
    public EquipmentData armEquipment;
    public EquipmentData torsoEquipment;
    public List<CardData> baseDeck = new List<CardData>();
    public int currentMapNode = 0;
    public int nodesCompleted = 0;

    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ResetForNewRun()
    {
        playerMaxHP = startingMaxHP;
        armEquipment = testArm;
        torsoEquipment = testTorso;

        // Set current HP to the fully calculated Max HP
        playerHP = GetMaxHP();

        baseDeck.Clear();
        baseDeck.AddRange(startingDeck);
        currentMapNode = 0;
        nodesCompleted = 0;
    }
    public int GetMaxEnergy()
    {
        int e = baseEnergy;
        if (armEquipment != null) e += armEquipment.bonusEnergy;
        if (torsoEquipment != null) e += torsoEquipment.bonusEnergy;
        return e;
    }
    public int GetMaxHP()
    {
        int bonus = 0;
        if (armEquipment != null) bonus += armEquipment.bonusMaxHP;
        if (torsoEquipment != null) bonus += torsoEquipment.bonusMaxHP;
        return playerMaxHP + bonus;
    }

    public List<CardData> GetEffectiveDeck()
    {
        var list = new List<CardData>(baseDeck);
        if (armEquipment != null && armEquipment.addedCards != null) list.AddRange(armEquipment.addedCards);
        if (torsoEquipment != null && torsoEquipment.addedCards != null) list.AddRange(torsoEquipment.addedCards);
        return list;
    }

    public bool Equip(EquipmentData item)
    {
        if (item == null) return false;

        // 1. Record the max HP before the swap
        int oldMaxHP = GetMaxHP();

        // 2. Apply the new equipment to the slot
        if (item.slot == EquipmentSlot.Arm) armEquipment = item;
        else torsoEquipment = item;

        // 3. Calculate the new max HP
        int newMaxHP = GetMaxHP();

        // 4. Calculate the difference
        int difference = newMaxHP - oldMaxHP;

        // 5. If they gained max HP, give them that much current HP
        if (difference > 0)
        {
            playerHP += difference;
        }

        // 6. Clamp (handles losing max HP without losing current HP unless over the new limit)
        ClampHP();
        return true;
    }

    void ClampHP()
    {
        if (playerHP > GetMaxHP()) playerHP = GetMaxHP();
        if (playerHP < 0) playerHP = 0;
    }
}