using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatusManager : MonoBehaviour
{
    public List<StatusInstance> statuses = new List<StatusInstance>();
    public TMP_Text displayText;


    public void ClearAll()
    {
        statuses.Clear();
        UpdateDisplay();
    }

    public void Add(StatusType type, int stacks, int duration)
    {
        if (stacks <= 0) return;

        var existing = statuses.Find(s => s.type == type);
        if (existing != null)
        {
            existing.stacks += stacks;
            if (existing.IsPermanent || duration < 0)
                existing.duration = -1;
            else
                existing.duration = Mathf.Max(existing.duration, duration);
        }
        else
        {
            statuses.Add(new StatusInstance(type, stacks, duration));
        }
        UpdateDisplay();
    }

    public int GetStacks(StatusType type)
    {
        var s = statuses.Find(x => x.type == type);
        return s != null ? s.stacks : 0;
    }

    public void TickDuration()
    {
        for (int i = statuses.Count - 1; i >= 0; i--)
        {
            if (statuses[i].IsPermanent) continue;
            statuses[i].duration--;
            if (statuses[i].duration <= 0)
                statuses.RemoveAt(i);
        }
        UpdateDisplay();
    }

    public void UpdateDisplay()
    {
        if (displayText == null) return;
        if (statuses.Count == 0) { displayText.text = ""; return; }

        var parts = new List<string>();
        foreach (var s in statuses)
        {
            string dur = s.IsPermanent ? "" : $" ({s.duration})";
            parts.Add($"{s.type} {s.stacks}{dur}");
        }
        displayText.text = string.Join(" · ", parts);
    }
}