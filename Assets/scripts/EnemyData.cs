using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Oranges/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Visuals")]
    public string enemyName = "Trash Krab";
    public Sprite sprite; // The picture of the enemy

    [Header("Stats")]
    public int maxHP = 40;
    public bool isBoss = false;

    [Header("Pattern")]
    public List<EnemyMove> pattern = new List<EnemyMove>()
    {
        new EnemyMove { name = "Attack", damage = 5 }

    };
}

