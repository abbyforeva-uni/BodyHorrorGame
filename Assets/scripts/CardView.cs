using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public CardData data;

    [Header("Selection visuals")]
    public Color selectedTint = new Color(1f, 0.9f, 0.5f, 1f);
    public float dragScale = 1.15f;

    Image frameImage;
    Image artImage;
    TMP_Text nameText;
    TMP_Text valueText;
    TMP_Text descriptionText;

    CanvasGroup canvasGroup;
    RectTransform rect;
    Transform homeParent;
    Vector3 homeScale;
    Color normalTint = Color.white;
    bool selected;
    bool dragging;

    [Header("Playability visual")]
    public Color unplayableTint = new Color(0.5f, 0.5f, 0.5f, 1f);
    bool playable = true;

    public bool IsSelected => selected;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        frameImage = FindChild<Image>("FrameImage");
        artImage = FindChild<Image>("ArtImage");
        nameText = FindChild<TMP_Text>("NameText");
        valueText = FindChild<TMP_Text>("ValueText");
        descriptionText = FindChild<TMP_Text>("DescriptionText");
    }

    T FindChild<T>(string name) where T : Component
    {
        var t = transform.Find(name);
        return t != null ? t.GetComponent<T>() : null;
    }

    public void Setup(CardData cardData)
    {
        data = cardData;
        if (nameText) nameText.text = cardData.cardName;
        if (valueText) { valueText.text = cardData.value.ToString(); valueText.color = cardData.valueColor; }
        if (descriptionText) descriptionText.text = cardData.description;
        if (artImage) { artImage.sprite = cardData.cardArt; artImage.enabled = cardData.cardArt != null; }
        if (frameImage)
        {
            if (cardData.cardFrame) frameImage.sprite = cardData.cardFrame;
            normalTint = frameImage.color;
        }
        homeScale = transform.localScale;
    }

    public void SetHome(Transform parent)
    {
        homeParent = parent;
        rect.SetParent(parent, false);
    }

    void ApplySelectionVisual() => transform.localScale = selected ? homeScale * dragScale : homeScale;

    public void SetPlayable(bool canPlay)
    {
        playable = canPlay;
        if (canvasGroup != null)
            canvasGroup.alpha = canPlay ? 1f : 0.45f;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (dragging) return;
        if (DragDropManager.Instance == null || !DragDropManager.Instance.CanInteract) return;
        if (!playable) return;                                    // lol
        selected = !selected;
        ApplySelectionVisual();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (DragDropManager.Instance == null || !DragDropManager.Instance.CanInteract) return;
        if (!playable) return;                                    // AP SYSTEm
        dragging = true;
        canvasGroup.blocksRaycasts = false;
        transform.SetParent(DragDropManager.Instance.dragLayer, false);
        transform.localScale = homeScale * dragScale;
    }

    public void OnDrag(PointerEventData e)
    {
        if (!dragging) return;
        rect.position = e.position;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!dragging) return;
        dragging = false;
        canvasGroup.blocksRaycasts = true;

        bool overZone = DragDropManager.Instance != null
            && DragDropManager.Instance.playZoneRect != null
            && RectTransformUtility.RectangleContainsScreenPoint(
                DragDropManager.Instance.playZoneRect, e.position, e.pressEventCamera);

        if (overZone && CombatManager.Instance != null)
        {
            CombatManager.Instance.PlaySingleCard(this);
            return;
        }

        if (homeParent != null)
        {
            transform.SetParent(homeParent, false);
            if (homeParent is RectTransform rt) LayoutRebuilder.ForceRebuildLayoutImmediate(rt);
        }
        transform.localScale = selected ? homeScale * dragScale : homeScale;
    }

    // ── Animation coroutines ────────────────────────────────────────────

    public IEnumerator LiftToScreen(Vector3 worldTarget, float duration = 0.25f)
    {
        Vector3 startPos = rect.position;

        transform.SetParent(DragDropManager.Instance.dragLayer, true);
        rect.position = startPos;

        canvasGroup.blocksRaycasts = false;

        Vector3 startScale = transform.localScale;
        Vector3 targetScale = homeScale * 1.3f;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            rect.position = Vector3.Lerp(startPos, worldTarget, p);
            transform.localScale = Vector3.Lerp(startScale, targetScale, p);
            yield return null;
        }

        rect.position = worldTarget;
        transform.localScale = targetScale;
    }

    public IEnumerator FadeOut(float duration = 0.2f)
    {
        Vector3 startScale = transform.localScale;
        Vector3 targetScale = startScale * 0.85f;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duration);
            canvasGroup.alpha = 1f - p;
            transform.localScale = Vector3.Lerp(startScale, targetScale, p);
            yield return null;
        }

        canvasGroup.alpha = 0f;
    }
}