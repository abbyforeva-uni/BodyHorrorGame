using System;
using System.Collections.Generic;
using UnityEngine;

public enum EquipmentSlot { Arm, Torso }

[Serializable]
public class StartingStatus
{
    public StatusType type = StatusType.Strength;
    public int stacks = 1;
    public int duration = -1;   // -1 = permanent for the combat
}

[CreateAssetMenu(fileName = "NewEquipment", menuName = "Oranges/Equipment Data")]
public class EquipmentData : ScriptableObject
{
    [Header("Identity")]
    public string equipmentName = "Equipment";
    public EquipmentSlot slot = EquipmentSlot.Arm;
    [TextArea] public string description = "";
    public Sprite icon;

    [Header("Persistent effects (applied once on equip)")]
    public int bonusMaxHP = 0;
    public List<CardData> addedCards = new List<CardData>();

    [Header("Per-combat effects (re-applied every fight)")]
    public int bonusEnergy = 0;
    public int startingBlock = 0;
    public List<StartingStatus> startingStatuses = new List<StartingStatus>();
}