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
        playerHP = playerMaxHP;
        armEquipment = testArm;
        torsoEquipment = testTorso;
        baseDeck.Clear();
        baseDeck.AddRange(startingDeck);
        currentMapNode = 0;
        nodesCompleted = 0;
        ClampHP();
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
        if (item.slot == EquipmentSlot.Arm) armEquipment = item;
        else torsoEquipment = item;
        ClampHP();
        return true;
    }

    void ClampHP()
    {
        if (playerHP > GetMaxHP()) playerHP = GetMaxHP();
        if (playerHP < 0) playerHP = 0;
    }
}