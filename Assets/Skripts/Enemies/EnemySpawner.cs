using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] StageProgress stageProgres;
    public List<EnemyData> enemis;
    [SerializeField] Vector2 spawnArea;
    public float spawnTime;
    GameObject player;
    float timer;

    private void Start()
    {
        if (GameManager.instance != null && GameManager.instance.GetPlayerTransform != null)
        {
            player = GameManager.instance.GetPlayerTransform.gameObject;
        }
    }

    public void Update()
    {
        if (player == null || enemis == null || enemis.Count == 0) { return; }

        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            int ZombiCaunt = Random.Range(0, enemis.Count);
            SpawnEnemy(enemis[ZombiCaunt]);
            timer = spawnTime;
        }
    }

    public void SpawnEnemy(EnemyData enemyToSpawn)
    {
        if (enemyToSpawn == null || enemyToSpawn.ZombiPrefab == null)
        {
            Debug.LogWarning("EnemySpawner: пропущен спавн — не заданы данные врага или префаб.");
            return;
        }

        try
        {
            Vector3 position = GenerateRandomPosition(spawnArea);
            position += player.transform.position;

            GameObject nevEnemy = Instantiate(enemyToSpawn.ZombiPrefab);
            nevEnemy.transform.position = position;

            EnemyBase newEnemyComponent = nevEnemy.GetComponent<EnemyBase>();
            if (newEnemyComponent != null)
            {
                newEnemyComponent.SetStats(enemyToSpawn.enemyStats);
                newEnemyComponent.UpgradeStatsForProgress(stageProgres.Progress);
            }
        }
        catch (System.Exception e)
        {
            // Ошибка одного врага не должна ломать весь спавн.
            Debug.LogError("Ошибка при создании врага " + enemyToSpawn.name + ": " + e.Message);
        }
    }

    public Vector3 GenerateRandomPosition(Vector2 vector2)
    {
        Vector3 position = new Vector3();
        float f = UnityEngine.Random.value > 0.5f ? -1f : 1f;
        if (UnityEngine.Random.value > 0.5f)
        {
            position.x = UnityEngine.Random.Range(-vector2.x, vector2.x);
            position.y = vector2.y * f;
        }
        else
        {
            position.y = UnityEngine.Random.Range(-vector2.y, vector2.y);
            position.x = vector2.x * f;
        }
        position.z = 0;
        return position;
    }
}
