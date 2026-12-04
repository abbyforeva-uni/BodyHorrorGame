using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckViewer : MonoBehaviour
{
    public static DeckViewer Instance { get; private set; }

    [Header("Wiring")]
    public RectTransform contentGrid;
    public CardView cardDisplayPrefab;
    public Button closeButton;
    public TMP_Text titleText;

    void Awake()
    {
        Instance = this;
        if (closeButton) closeButton.onClick.AddListener(Close);
    }

    void OnEnable() { Refresh(); }

    public void Close() { gameObject.SetActive(false); }

    void Refresh()
    {
        if (contentGrid == null) return;

        for (int i = contentGrid.childCount - 1; i >= 0; i--)
            DestroyImmediate(contentGrid.GetChild(i).gameObject);

        // Read directly from RunState!
        var cards = RunState.Instance != null ? RunState.Instance.GetEffectiveDeck() : new System.Collections.Generic.List<CardData>();

        if (titleText) titleText.text = $"Deck ({cards.Count})";

        foreach (var data in cards)
        {
            CardView view = Instantiate(cardDisplayPrefab, contentGrid);
            view.Setup(data);
            view.enabled = false;

            CanvasGroup cg = view.GetComponent<CanvasGroup>();
            if (cg) { cg.interactable = false; cg.blocksRaycasts = false; }
        }
    }
}