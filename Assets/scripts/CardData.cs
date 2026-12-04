using UnityEngine;

public enum CardType { Attack, Defend, Special }

[CreateAssetMenu(fileName = "NewCard", menuName = "Oranges/Card Data")]
public class CardData : ScriptableObject
{
    [Header("Identity")]
    public string cardName = "Card";

    [TextArea(3, 10)] public string description = "";

    [Header("Stats")]
    public CardType cardType = CardType.Attack;
    [Range(0, 3)] public int energyCost = 1;
    public int value = 0;

    [Header("Dual Effect (Optional)")]
    public int extraDamage = 0;
    public int extraBlock = 0;

    [Header("Visuals")]
    public Color valueColor = Color.red;
    public Sprite cardArt;
    public Sprite cardFrame;

    [Header("Flags")]
    public bool isSpoiled = false;

    [Header("Status (optional)")]
    public bool appliesStatus = false;
    public bool statusTargetsEnemy = true;
    public StatusType statusType = StatusType.Weak;
    [Range(1, 10)] public int statusStacks = 1;
    [Range(-1, 10)] public int statusDuration = 1;

    [Header("Card draw (optional)")]
    [Range(0, 5)] public int drawCards = 0;

    [Header("Energy (optional)")]
    [Range(0, 5)] public int energyGain = 0;
}
