using UnityEngine;
using UnityEngine.UI;

public class ViewerManager : MonoBehaviour
{
    [Header("Wiring")]
    public Button openDeckButton;
    public Button openDrawPileButton;
    public DeckViewer deckViewer;
    public DrawPileViewer drawPileViewer;

    void Awake()
    {
        if (openDeckButton) openDeckButton.onClick.AddListener(OpenDeck);
        if (openDrawPileButton) openDrawPileButton.onClick.AddListener(OpenDrawPile);
    }

    void OpenDeck()
    {
        if (deckViewer) deckViewer.gameObject.SetActive(true);
    }

    void OpenDrawPile()
    {
        if (drawPileViewer) drawPileViewer.gameObject.SetActive(true);
    }
}