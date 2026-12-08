using System.Collections.Generic;
using UnityEngine;

public class UnlockContent : MonoBehaviour
{
    public AchievementsData achivmentsData;

    public List<GameObject> weponButtons;

    public Transform weponPanel;


    private void Start()
    {
        CheckUnlocks();
    }
    public void CheckUnlocks()
    {
        for(int i = 0; i < achivmentsData.achivments.Count; i++) 
        {
            if (achivmentsData.achivments[i].unlocType != UnlockType.Upgrade && achivmentsData.achivments[i].isDone.IsDone == true )
            {
                AddUnlocButton(i ,achivmentsData.achivments[i].weponButtonNumber);
            }
        }
    }

    public void AddUnlocButton(int achivmentNumber, int weponButtonNumber)
    {
        if (achivmentsData.achivments[achivmentNumber].unlocType == UnlockType.Weapon)
        {
            if (weponButtonNumber >= 0 && weponButtonNumber < weponButtons.Count)
            {
                weponButtons[weponButtonNumber].SetActive(true);
            }
        }
        // Типы UnlockType.Character и UnlockType.World пока не реализованы
    }
    
}
