using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI; // Needed for Image

[System.Serializable]
public class EnemyMove
{
    public string name = "Attack";
    public int damage = 5;
    public int blockGain = 0;
    public bool appliesStatus = false;
    public bool statusTargetsSelf = false;
    public StatusType statusType = StatusType.Weak;
    public int statusStacks = 1;
    public int statusDuration = 1;
    public bool isBoss = false;
}

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public int maxHP = 40;
    public int currentHP = 40;
    public int currentBlock = 0;
    public bool isBoss = false;

    [Header("Attack pattern — loops forever")]
    public List<EnemyMove> pattern = new List<EnemyMove>();

    [Header("UI")]
    public TMP_Text intentText;
    public TMP_Text blockText;
    public Image enemyImage;
    public TMP_Text enemyNameText;

    int index;

    public EnemyMove CurrentMove => pattern.Count == 0 ? null : pattern[index % pattern.Count];

    public void Initialize(EnemyData data)
    {
        if (data == null) return;

        maxHP = data.maxHP;
        currentHP = maxHP;
        currentBlock = 0;
        isBoss = data.isBoss;


        pattern = new List<EnemyMove>();
        foreach (var move in data.pattern)
        {
            pattern.Add(new EnemyMove
            {
                name = move.name,
                damage = move.damage,
                blockGain = move.blockGain,
                appliesStatus = move.appliesStatus,
                statusTargetsSelf = move.statusTargetsSelf,
                statusType = move.statusType,
                statusStacks = move.statusStacks,
                statusDuration = move.statusDuration
            });
        }

        if (enemyImage != null && data.sprite != null)
            enemyImage.sprite = data.sprite;

        // NEW: SET THE ENEMY NAME
        if (enemyNameText != null)
            enemyNameText.text = data.enemyName;

        index = 0;
        UpdateIntentDisplay();
        UpdateBlockDisplay();
    }

    public void AdvancePattern()
    {
        if (pattern.Count == 0) return;
        index = (index + 1) % pattern.Count;
        UpdateIntentDisplay();
    }

    public void UpdateIntentDisplay()
    {
        if (intentText == null) return;
        var move = CurrentMove;
        if (move == null) { intentText.text = ""; return; }

        // Build the intent string dynamically based on what the move does
        if (move.damage > 0 && move.blockGain > 0)
            intentText.text = $"{move.name}: {move.damage} DMG, {move.blockGain} BLK";
        else if (move.blockGain > 0)
            intentText.text = $"{move.name}: {move.blockGain} BLK";
        else
            intentText.text = $"{move.name}: {move.damage}";

        intentText.color = move.damage > 0
            ? new Color(0.9f, 0.2f, 0.2f)
            : new Color(0.3f, 0.6f, 1f);
    }

    public void UpdateBlockDisplay()
    {
        if (blockText != null)
            blockText.text = currentBlock > 0 ? $"Block: {currentBlock}" : "";
    }

    public void ResetPattern()
    {
        index = 0;
        currentHP = maxHP;
        currentBlock = 0;
        UpdateIntentDisplay();
        UpdateBlockDisplay();
    }
}