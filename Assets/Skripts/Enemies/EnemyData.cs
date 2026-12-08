using UnityEngine;

[CreateAssetMenu]
public class EnemyData : ScriptableObject
{
    public string Name;
    public GameObject ZombiPrefab;
    public EnemyStats enemyStats;
}
