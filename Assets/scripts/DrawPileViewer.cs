using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DrawPileViewer : MonoBehaviour
{
    public static DrawPileViewer Instance { get; private set; }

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