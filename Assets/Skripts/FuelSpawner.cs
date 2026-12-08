using UnityEngine;

public class FuelSpawner : MonoBehaviour
{
    private float tymer;
    [SerializeField] private float SpawnBenzinTyme;
    [SerializeField] private Vector2 spawnArea;
    [SerializeField] private GameObject benzin;
    [SerializeField] private EnemySpawner randomSpawn;
    private GameObject player;
    private void Awake()
    {
        if (GameManager.instance != null && GameManager.instance.GetPlayerTransform != null)
        {
            player = GameManager.instance.GetPlayerTransform.gameObject;
        }
        randomSpawn = FindFirstObjectByType<EnemySpawner>();
    }
    public void Update()
    {
        if (player == null) { return; }

        tymer -= Time.deltaTime;
        if (tymer < 0)
        {
            BenzinGenerate(benzin);
            tymer = SpawnBenzinTyme;
        }
    }
    public void BenzinGenerate(GameObject benzin)
    {
        Vector3 position = randomSpawn.GenerateRandomPosition(spawnArea);
        position += player.transform.position;

        GameObject newBenzin = Instantiate(benzin);
        newBenzin.transform.position = position;
    }
}
