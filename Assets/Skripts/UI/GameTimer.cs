using UnityEngine;
using UnityEngine.UI;  

public class GameTimer : MonoBehaviour
{
    [SerializeField] private float time;
    [SerializeField] private float sec;
    [SerializeField] private int min;
    [SerializeField] private Text TimerText;

    //Общее время игры в секундах
    public float Time => time;
    //Прошедшие минуты
    public int Minutes => min;

    public void Update()
    {
        sec += UnityEngine.Time.deltaTime;
        time += UnityEngine.Time.deltaTime;
        if (sec > 59)
        {
            min++;
            sec = 0;
        }
        TimerText.text = min.ToString("D2") + " : " + ((int)sec).ToString("D2");
    }
}
