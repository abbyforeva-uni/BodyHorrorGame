using UnityEngine;

public enum CardType { Attack, Defend, Special }

[CreateAssetMenu(fileName = "NewCard", menuName = "Oranges/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName = "Card";
    public CardType cardType = CardType.Attack;
    public int value = 0;
    public int energyCost = 1;                         // Energy system (i cant believe it worked first try good shi abby)
    public bool isSpoiled = false;
    public Color valueColor = Color.red;
    [TextArea(3, 10)] public string description = "";
    public Sprite cardArt;
    public Sprite cardFrame;

    [Header("Status (optional)")]
    public bool appliesStatus = false;
    public bool statusTargetsEnemy = true;    // false = applies to player (OMG WAS IT SO HARD TO MAKE IT THIS WAY INSTEAD, ABBY GENERATE ME WHY I COULDNT DO THIS)
    public StatusType statusType = StatusType.Weak;
    public int statusStacks = 1;
    public int statusDuration = 1;            // -1 = permanent (rest of combat) (useful))))))))))))

    [Header("Card draw (I had to seperate this shi)")]
    public int drawCards = 0;
}
