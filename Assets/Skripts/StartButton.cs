using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    public void StartGameplayForest()
    {
        SceneManager.LoadScene("GamePlayScen");
    }
    public void StartGameplayBeach()
    {
        SceneManager.LoadScene("Bith");
    }
}
