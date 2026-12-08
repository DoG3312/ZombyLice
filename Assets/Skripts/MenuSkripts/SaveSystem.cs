using System;
using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    public AchievementsData achivmentsData;
    public SettingsData setingsData;
    public bool isMenu;

    private void Awake()
    {
        if (isMenu)
        {
            SetingsLoad();
            SayveLoad();
        }
    }

    public void SatingsSaiving()
    {
        PlayerPrefs.SetFloat("Music", setingsData.musicValume);
        PlayerPrefs.SetFloat("SaundsValume", setingsData.saundsValume);
    }

    public void SetingsLoad()
    {
        setingsData.musicValume = PlayerPrefs.GetFloat("Music");
        setingsData.saundsValume = PlayerPrefs.GetFloat("SaundsValume");
    }
    public void Sayvinge()
    {
        try
        {
            SatingsSaiving();
            Saving();
            PlayerPrefs.Save();
        }
        catch (Exception e)
        {
            Debug.LogError("Не удалось сохранить прогресс: " + e.Message);
        }
    }

    public void Saving()
    {
        for (int i = 0;  i < achivmentsData.achivments.Count; i++)
        {
            PlayerPrefs.SetInt(achivmentsData.achivments[i].achivmentNumber, Convert.ToInt32(achivmentsData.achivments[i].isDone.IsDone));
        }
    }

    public void SayveLoad()
    {
        try
        {
            for(int i = 0; i < achivmentsData.achivments.Count; i++)
            {
                achivmentsData.achivments[i].isDone.IsDone = Convert.ToBoolean(PlayerPrefs.GetInt(achivmentsData.achivments[i].achivmentNumber));
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Не удалось загрузить прогресс: " + e.Message);
        }
    }
}
