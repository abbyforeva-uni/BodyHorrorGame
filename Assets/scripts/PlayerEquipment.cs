using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    public EquipmentData armSlot;
    public EquipmentData torsoSlot;

    public EquipmentData Get(EquipmentSlot slot) =>
        slot == EquipmentSlot.Arm ? armSlot : torsoSlot;

    public bool Equip(EquipmentData item)
    {
        if (item == null) return false;
        if (item.slot == EquipmentSlot.Arm) armSlot = item;
        else torsoSlot = item;
        return true;
    }

    public int GetTotalBonusMaxHP() =>
        (armSlot != null ? armSlot.bonusMaxHP : 0) +
        (torsoSlot != null ? torsoSlot.bonusMaxHP : 0);

    public int GetTotalBonusEnergy() =>
        (armSlot != null ? armSlot.bonusEnergy : 0) +
        (torsoSlot != null ? torsoSlot.bonusEnergy : 0);

    public int GetTotalStartingBlock() =>
        (armSlot != null ? armSlot.startingBlock : 0) +
        (torsoSlot != null ? torsoSlot.startingBlock : 0);

    public System.Collections.Generic.List<CardData> GetEquipmentCards()
    {
        var list = new System.Collections.Generic.List<CardData>();
        if (armSlot != null && armSlot.addedCards != null) list.AddRange(armSlot.addedCards);
        if (torsoSlot != null && torsoSlot.addedCards != null) list.AddRange(torsoSlot.addedCards);
        return list;
    }
}