using UnityEngine;

public class AchievementChecker : MonoBehaviour
{
    public AchievementsData achivments;
    public KillCounter killChetchic;
    public GameTimer lifeTymer;
    public AchievementAnim achivmentAnim;
    public DataContainer dataContainer;
    public WorldType worldType = WorldType.Forest;

    public float checTime = 10f;
    public float achiwmentWisionTyme;
    private float timer;

    private void Start()
    {
        achivmentAnim = GetComponent<AchievementAnim>();
    }

    private void Update()
    {
        if (timer > checTime)
        {
            CheckAchievements();
            timer = 0;
        }
        else
        {
            timer += Time.deltaTime;
        }
    }

    public void CheckAchievements()
    {
        for (int i = 0; i < achivments.achivments.Count; i++)
        {
            if (achivments.achivments[i].isDone.IsDone == false)
            {
                switch (achivments.achivments[i].achiwmentType)
                {
                    case AchievementType.Kills:
                        CheckKillAchievement(i);
                        break;
                    case AchievementType.LifeTime:
                        CheckLifetimeAchievement(i);
                        break;
                }
            }
        }
    }

    public void CheckKillAchievement(int achivmentNumper)
    {
        if (achivments.achivments[achivmentNumper].worldType == worldType || achivments.achivments[achivmentNumper].worldType == WorldType.AnyWorld)
        {
            if (dataContainer.selektedCharacter.stats.notWepon == false && achivments.achivments[achivmentNumper].weponType == WeaponType.AnyGun)
            {
                if (achivments.achivments[achivmentNumper].characterType == dataContainer.selektedCharacter.characterType || achivments.achivments[achivmentNumper].characterType == CharacterType.AnyCharacter)
                {
                    if (killChetchic.GetKills > achivments.achivments[achivmentNumper].zombiKils)
                    {
                        CompleteAchievement(achivmentNumper);
                    }
                }
            }
            else if (achivments.achivments[achivmentNumper].weponType == dataContainer.selectedWepon.weponType || achivments.achivments[achivmentNumper].weponType == WeaponType.AnyGun)
            {
                if (achivments.achivments[achivmentNumper].characterType == dataContainer.selektedCharacter.characterType || achivments.achivments[achivmentNumper].characterType == CharacterType.AnyCharacter)
                {
                    if (killChetchic.GetKills > achivments.achivments[achivmentNumper].zombiKils)
                    {
                        CompleteAchievement(achivmentNumper);
                    }
                }
            }
            else
            {

            }
        }
    }
    public void CheckLifetimeAchievement(int achivmentNumper)
    {
        if (achivments.achivments[achivmentNumper].worldType == worldType || achivments.achivments[achivmentNumper].worldType == WorldType.AnyWorld)
        {
            if (dataContainer.selektedCharacter.stats.notWepon == false && achivments.achivments[achivmentNumper].weponType == WeaponType.AnyGun)
            {
                if (achivments.achivments[achivmentNumper].characterType == dataContainer.selektedCharacter.characterType || achivments.achivments[achivmentNumper].characterType == CharacterType.AnyCharacter)
                {
                    if (lifeTymer.Minutes == achivments.achivments[achivmentNumper].lifeTymeMin)
                    {
                        CompleteAchievement(achivmentNumper);
                    }
                }
            }
            else if (achivments.achivments[achivmentNumper].weponType == dataContainer.selectedWepon.weponType || achivments.achivments[achivmentNumper].weponType == WeaponType.AnyGun)
            {
                if (achivments.achivments[achivmentNumper].characterType == dataContainer.selektedCharacter.characterType || achivments.achivments[achivmentNumper].characterType == CharacterType.AnyCharacter)
                {
                    if (lifeTymer.Minutes == achivments.achivments[achivmentNumper].lifeTymeMin)
                    {
                        CompleteAchievement(achivmentNumper);
                    }
                }
            }
            else
            {

            }
        }
    }

    public void CompleteAchievement(int achivmentNumper)
    {
        achivments.achivments[achivmentNumper].isDone.IsDone = true;
        StartCoroutine(achivmentAnim.PlayAchievementAnimation(achivmentNumper, achiwmentWisionTyme));
    }
}
