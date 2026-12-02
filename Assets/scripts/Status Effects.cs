using System;

public enum StatusType
{
    Strength,    // +stacks damage to outgoing attacks
    Weak,        // -stacks damage to outgoing attacks
    Vulnerable,  // +stacks damage taken from incoming attacks
}

[Serializable]
public class StatusInstance
{
    public StatusType type;
    public int stacks;
    public int duration;    // -1 = permanent (rest of combat)

    public bool IsPermanent => duration < 0;

    public StatusInstance() { }
    public StatusInstance(StatusType t, int s, int d)
    {
        type = t;
        stacks = s;
        duration = d;
    }
}