using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentViewer : MonoBehaviour
{
    public Image armIcon;
    public Image torsoIcon;
    public TMP_Text armName;
    public TMP_Text torsoName;
    public TMP_Text armDesc;
    public TMP_Text torsoDesc;
    public Button closeButton;

    void Awake()
    {
        if (closeButton) closeButton.onClick.AddListener(Close);
    }

    void OnEnable() { Refresh(); }

    public void Close() { gameObject.SetActive(false); }

    void Refresh()
    {
        if (RunState.Instance == null) return;
        Fill(RunState.Instance.armEquipment, armIcon, armName, armDesc, "Arm — Empty");
        Fill(RunState.Instance.torsoEquipment, torsoIcon, torsoName, torsoDesc, "Torso — Empty");
    }

    void Fill(EquipmentData data, Image icon, TMP_Text nameLabel, TMP_Text desc, string emptyLabel)
    {
        if (data == null)
        {
            if (icon) { icon.enabled = false; icon.sprite = null; }
            if (nameLabel) nameLabel.text = emptyLabel;
            if (desc) desc.text = "";
        }
        else
        {
            if (icon) { icon.enabled = data.icon != null; icon.sprite = data.icon; }
            if (nameLabel) nameLabel.text = data.equipmentName;
            if (desc) desc.text = data.description;
        }
    }
}