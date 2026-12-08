using UnityEngine;

public class GameOverScript : MonoBehaviour
{
    public float timeToTheEnd;
    public GameObject GameOverPanel;
    public GameObject CanchalGamePanel;
    public string SpawnerTag;
    public string ZombiTag;
    LevelUpManager levlUpManeger;
    [SerializeField] GameTimer tymer;
    [SerializeField] PauseManager pausMeneger;
    private void Awake()
    {
        tymer = FindFirstObjectByType<GameTimer>();
        pausMeneger = FindFirstObjectByType<PauseManager>();
        levlUpManeger = FindFirstObjectByType<LevelUpManager>();
    }
    public void GameOwer()
    {
        GetComponent<PlayerController>().enabled = false;
        if (tymer.Time < timeToTheEnd)
        {
            GameOverPanel.SetActive(true);
        }
        else
        {
            CanchalGamePanel.SetActive(true);
        }
        levlUpManeger.IsBusy = true;
        DestroyObjectByTag(SpawnerTag);
        DestroyObjectByTag(ZombiTag);
        pausMeneger.PausGame();

    }
    void DestroyObjectByTag(string tagToDestroy)
    {
        GameObject[] objectsToDestroy = GameObject.FindGameObjectsWithTag(tagToDestroy);
        foreach (GameObject objectToDestroy in objectsToDestroy)
        {
            Destroy(objectToDestroy);
        }
    }
}
