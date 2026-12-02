using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeckViewer : MonoBehaviour
{
    public static DeckViewer Instance { get; private set; }

    [Header("Wiring")]
    public PlayerHand playerHand;
    public RectTransform contentGrid;
    public CardView cardDisplayPrefab;
    public Button closeButton;
    public TMP_Text titleText;

    void Awake()
    {
        Instance = this;
        if (closeButton) closeButton.onClick.AddListener(Close);
    }

    void OnEnable()
    {
        Refresh();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    void Refresh()
    {
        if (contentGrid == null || playerHand == null) return;

        for (int i = contentGrid.childCount - 1; i >= 0; i--)
            DestroyImmediate(contentGrid.GetChild(i).gameObject);

        var cards = playerHand.deck;
        if (titleText) titleText.text = $"Equipment ({cards.Count})";

        foreach (var data in cards)
        {
            CardView view = Instantiate(cardDisplayPrefab, contentGrid);
            view.Setup(data);
            view.enabled = false;
            CanvasGroup cg = view.GetComponent<CanvasGroup>();
            if (cg) { cg.interactable = false; cg.blocksRaycasts = false; }

            if (data.isSpoiled)
            {
                var label = view.transform.Find("SpoiledLabel");
                if (label != null) label.gameObject.SetActive(true);
            }

        }

    }
}