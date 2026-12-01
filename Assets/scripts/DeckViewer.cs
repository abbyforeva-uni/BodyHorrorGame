using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DeckViewer : MonoBehaviour
{
    public static DeckViewer Instance { get; private set; }

    [Header("Wiring")]
    public PlayerHand playerHand;
    public RectTransform contentGrid;
    public CardView cardDisplayPrefab;
    public Button openButton;
    public Button closeButton;
    public TMP_Text titleText;

    void Awake()
    {
        Instance = this;
        if (openButton) openButton.onClick.AddListener(Open);
        if (closeButton) closeButton.onClick.AddListener(Close);
        gameObject.SetActive(false);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        Refresh();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    void Refresh()
    {
        for (int i = contentGrid.childCount - 1; i >= 0; i--)
            DestroyImmediate(contentGrid.GetChild(i).gameObject);

        var cards = playerHand.drawPile;
        if (titleText) titleText.text = $"Draw Pile ({cards.Count})";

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