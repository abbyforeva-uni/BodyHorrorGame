using UnityEngine;

public class DragDropManager : MonoBehaviour
{
    public static DragDropManager Instance { get; private set; }

    public RectTransform dragLayer;
    public RectTransform playZoneRect;
    public bool CanInteract { get; set; } = true;

    void Awake() { Instance = this; }
}