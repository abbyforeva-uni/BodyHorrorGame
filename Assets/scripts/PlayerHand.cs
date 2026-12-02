using System.Collections.Generic;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
    [Header("Wiring")]
    public RectTransform handContainer;
    public CardView cardPrefab;

    [Header("Base deck — the cards the player always owns")]
    public List<CardData> baseDeck = new List<CardData>();

    [Header("Equipment source")]
    public PlayerEquipment equipment;

    [HideInInspector] public List<CardData> deck = new List<CardData>();       // base + equipment stuff goes here mkay
    [HideInInspector] public List<CardData> drawPile = new List<CardData>();
    [HideInInspector] public List<CardData> discardPile = new List<CardData>();
    [HideInInspector] public List<CardView> handViews = new List<CardView>();

    public void Initialize()
    {
        RebuildDeck();

        drawPile.Clear();
        discardPile.Clear();
        ClearHand();
        drawPile.AddRange(deck);
        Shuffle(drawPile);
    }

    public void RebuildDeck()
    {
        deck.Clear();
        deck.AddRange(baseDeck);
        if (equipment != null)
            deck.AddRange(equipment.GetEquipmentCards());
    }

    void Shuffle(List<CardData> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int j = Random.Range(i, list.Count);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    public void DrawRandom(int count)
    {
        if (cardPrefab == null || handContainer == null) return;

        for (int i = 0; i < count; i++)
        {
            if (drawPile.Count == 0)
            {
                if (discardPile.Count == 0) break;
                drawPile.AddRange(discardPile);
                discardPile.Clear();
                Shuffle(drawPile);
            }

            CardData data = drawPile[0];
            drawPile.RemoveAt(0);

            CardView view = Instantiate(cardPrefab, handContainer);
            view.Setup(data);
            view.SetHome(handContainer);
            handViews.Add(view);
        }
    }

    public void Discard(CardView card)
    {
        if (card == null) return;
        handViews.Remove(card);
        if (card.data != null && !card.data.isSpoiled) discardPile.Add(card.data);
        Destroy(card.gameObject);
    }

    public List<CardView> GetSelectedCards()
    {
        var list = new List<CardView>();
        foreach (var c in handViews)
            if (c != null && c.IsSelected) list.Add(c);
        return list;
    }

    public void DiscardAllSelected()
    {
        var sel = new List<CardView>(GetSelectedCards());
        foreach (var c in sel) Discard(c);
    }

    public void ClearHand()
    {
        foreach (var c in handViews)
            if (c) Destroy(c.gameObject);
        handViews.Clear();
    }
}