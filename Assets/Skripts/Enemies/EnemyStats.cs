using System;
using UnityEngine;

[Serializable]
public class EnemyStats
{
    public int Hels;
    public int ZombiDamage;
    public float normalSped = 0.06f;
    public float EnemiXP;

    public EnemyStats(EnemyStats enemyStats)
    {
        this.Hels = enemyStats.Hels;
        this.ZombiDamage = enemyStats.ZombiDamage;
        this.normalSped = enemyStats.normalSped;
        this.EnemiXP = enemyStats.EnemiXP;
    }

    public void ApplyProgress(float progres)
    {
        this.Hels = (int)(Hels * progres);
    }
}
