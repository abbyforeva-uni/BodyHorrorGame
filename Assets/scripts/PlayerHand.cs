using System.Collections.Generic;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
    [Header("Wiring")]
    public RectTransform handContainer;
    public CardView cardPrefab;

    [HideInInspector] public List<CardData> deck = new List<CardData>();
    [HideInInspector] public List<CardData> drawPile = new List<CardData>();
    [HideInInspector] public List<CardData> discardPile = new List<CardData>();
    [HideInInspector] public List<CardView> handViews = new List<CardView>();

    public void Initialize()
    {
        RebuildDeck();
        drawPile.Clear();
        discardPile.Clear();
        ClearHand();

        // Copy deck to draw pile
        drawPile.AddRange(deck);
        Shuffle(drawPile);

        Debug.Log($"<color=green>[INIT]</color> Draw Pile: {drawPile.Count}, Discard: {discardPile.Count}, Hand: {handViews.Count}");
    }

    public void RebuildDeck()
    {
        deck.Clear();
        if (RunState.Instance != null)
            deck.AddRange(RunState.Instance.GetEffectiveDeck());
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
                if (discardPile.Count == 0)
                {
                    Debug.Log("<color=red>[DRAW FAIL]</color> Both Draw and Discard piles are empty. Card lost forever!");
                    break;
                }

                Debug.Log($"<color=yellow>[RESHUFFLE]</color> Moving {discardPile.Count} cards from Discard to Draw Pile.");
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

        Debug.Log($"<color=cyan>[DRAW]</color> Drew cards. Draw Pile: {drawPile.Count}, Discard: {discardPile.Count}, Hand: {handViews.Count}");
    }

    public void Discard(CardView card)
    {
        if (card == null) return;
        handViews.Remove(card);

        if (card.data != null && !card.data.isSpoiled)
            discardPile.Add(card.data);

        Destroy(card.gameObject);
    }

    // THIS IS THE CRITICAL FIX: Unplayed cards MUST go to the discard pile!
    public void ClearHand()
    {
        foreach (var c in handViews)
        {
            if (c != null)
            {
                if (c.data != null && !c.data.isSpoiled)
                    discardPile.Add(c.data);

                Destroy(c.gameObject);
            }
        }
        handViews.Clear();
    }

    public List<CardView> GetSelectedCards()
    {
        var list = new List<CardView>();
        foreach (var c in handViews) if (c != null && c.IsSelected) list.Add(c);
        return list;
    }

    public void DiscardAllSelected()
    {
        var sel = new List<CardView>(GetSelectedCards());
        foreach (var c in sel) Discard(c);
    }
}