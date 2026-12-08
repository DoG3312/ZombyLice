using UnityEngine;

public class PauseManager : MonoBehaviour
{
    public void PausGame()
    {
        Time.timeScale = 0;
    }
    public void UnPausGame()
    {
        Time.timeScale = 1;
    }
}
