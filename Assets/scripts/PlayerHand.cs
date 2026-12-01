using System.Collections.Generic;
using UnityEngine;

public class PlayerHand : MonoBehaviour
{
    public RectTransform handContainer;
    public CardView cardPrefab;
    public List<CardData> deck = new List<CardData>();

    [HideInInspector] public List<CardView> handViews = new List<CardView>();

    public void DrawRandom(int count)
    {
        if (deck.Count == 0 || cardPrefab == null || handContainer == null) return;
        for (int i = 0; i < count; i++)
        {
            var data = deck[Random.Range(0, deck.Count)];
            var view = Instantiate(cardPrefab, handContainer);
            view.Setup(data);
            view.SetHome(handContainer);
            handViews.Add(view);
        }
    }

    public List<CardView> GetSelectedCards()
    {
        var list = new List<CardView>();
        foreach (var c in handViews) if (c != null && c.IsSelected) list.Add(c);
        return list;
    }

    public void DiscardAllSelected()
    {
        var sel = GetSelectedCards();
        foreach (var c in sel) { handViews.Remove(c); Destroy(c.gameObject); }
    }

    public void ClearHand()
    {
        foreach (var c in handViews) if (c) Destroy(c.gameObject);
        handViews.Clear();
    }
}