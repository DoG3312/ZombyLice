using UnityEngine;

public class AddAchievementUnlocks : MonoBehaviour
{
    public DataContainer dataContainer;
    public AchievementsData achivmentsData;

    private void Start()
    {
        AddUnlocs();
    }

    public void AddUnlocs()
    {
        for (int i = 0; i < achivmentsData.achivments.Count; i++) // Проходим по всем ачивкам
        {
            AchievementData achivment = achivmentsData.achivments[i];
            if (!achivment.isDone.IsDone) { continue; } // Ачивка ещё не выполнена

            for (int y = 0; y < dataContainer.allUbgreats.Count; y++) // Ищем нужный апгрейд
            {
                UpgradeData ubgreat = dataContainer.allUbgreats[y];
                if (achivment.whatInUbgreat != ubgreat) { continue; }

                if (!ubgreat.ubgreatTre.Contains(achivment.abgreatsIn)) // Добавляем, только если такого апгрейда ещё нет
                {
                    ubgreat.ubgreatTre.Add(achivment.abgreatsIn);
                }
            }
        }
    }
}
