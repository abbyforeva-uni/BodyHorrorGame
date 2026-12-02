using UnityEngine;
using UnityEngine.UI;

public class ViewerManager : MonoBehaviour
{
    [Header("Wiring")]
    public Button openDeckButton;
    public Button openDrawPileButton;
    public Button openEquipmentButton;
    public DeckViewer deckViewer;
    public DrawPileViewer drawPileViewer;
    public EquipmentViewer equipmentViewer;

    void Awake()
    {
        if (openDeckButton) openDeckButton.onClick.AddListener(OpenDeck);
        if (openDrawPileButton) openDrawPileButton.onClick.AddListener(OpenDrawPile);
        if (openEquipmentButton) openEquipmentButton.onClick.AddListener(OpenEquipment);
    }

    void OpenDeck() { if (deckViewer) deckViewer.gameObject.SetActive(true); }
    void OpenDrawPile() { if (drawPileViewer) drawPileViewer.gameObject.SetActive(true); }
    void OpenEquipment() { if (equipmentViewer) equipmentViewer.gameObject.SetActive(true); }
}