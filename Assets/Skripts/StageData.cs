using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class StageEvent
{
    public float time;
    public List <EnemyData> EnemyToSpawn;
    public int count;
    public float spawnRate;
}

[CreateAssetMenu]
public class StageData : ScriptableObject
{
    public List<StageEvent> StageEvents;
}
