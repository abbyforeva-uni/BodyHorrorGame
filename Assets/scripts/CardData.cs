using UnityEngine;

public enum CardType { Attack, Defend, Special }

[CreateAssetMenu(fileName = "NewCard", menuName = "Oranges/Card Data")]
public class CardData : ScriptableObject
{
    public string cardName = "Card";
    public CardType cardType = CardType.Attack;
    public int value = 0;
    public Color valueColor = Color.red;
    public string description = "";
    public Sprite cardArt;
    public Sprite cardFrame;
}