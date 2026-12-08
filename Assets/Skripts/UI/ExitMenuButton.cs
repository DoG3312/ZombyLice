using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitMenuButton : MonoBehaviour
{
    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
        Time.timeScale = 1.0f;
    }
}
