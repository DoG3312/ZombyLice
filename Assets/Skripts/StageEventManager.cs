using UnityEngine;

public class StageEventManager : MonoBehaviour
{
    [SerializeField] StageData stageData;
    [SerializeField] EnemySpawner randomSpawn;
    [SerializeField] private GameTimer tymer;
    int eventIndex;
    private void Awake()
    {
        tymer = FindFirstObjectByType<GameTimer>();
        randomSpawn = FindFirstObjectByType<EnemySpawner>();
    }
    private void Update()
    {
        if (eventIndex >= stageData.StageEvents.Count)  { return; }
        if (tymer.Time > stageData.StageEvents[eventIndex].time)
        {
            StageEvent stageEvent = stageData.StageEvents[eventIndex];
            randomSpawn.enemis = stageEvent.EnemyToSpawn;
            randomSpawn.spawnTime = stageEvent.spawnRate;

            if (stageEvent.EnemyToSpawn.Count > 0)
            {
                for (int i = 0; i < stageEvent.count; i++)
                {
                    int randomMob = Random.Range(0, stageEvent.EnemyToSpawn.Count);
                    randomSpawn.SpawnEnemy(stageEvent.EnemyToSpawn[randomMob]);
                }
            }
            eventIndex += 1;
        }
    }
}
