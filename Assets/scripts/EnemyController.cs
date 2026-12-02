using System.Collections.Generic;
using TMPro;
using UnityEngine;

[System.Serializable]
public class EnemyMove
{
    public string name = "Attack";
    public int damage = 5;

    public bool appliesStatus = false;
    public StatusType statusType = StatusType.Weak;
    public int statusStacks = 1;
    public int statusDuration = 1;
}



public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    public int maxHP = 40;
    public int currentHP = 40;

    [Header("Attack pattern — loops forever")]
    public List<EnemyMove> pattern = new List<EnemyMove>()
    {
        new EnemyMove { name = "Attack", damage = 5 },
        new EnemyMove { name = "Heavy Attack", damage = 8 },
        new EnemyMove { name = "Attack", damage = 3 },
    };

    [Header("Intent display")]
    public TMP_Text intentText;

    int index;

    public EnemyMove CurrentMove => pattern.Count == 0 ? null : pattern[index % pattern.Count];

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
        intentText.text = $"{move.name}: {move.damage}";
        intentText.color = move.damage > 0
            ? new Color(0.9f, 0.2f, 0.2f)
            : new Color(0.5f, 0.75f, 1f);
    }

    public void ResetPattern()
    {
        index = 0;
        currentHP = maxHP;
        UpdateIntentDisplay();
    }
}