using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class AchievementAnim : MonoBehaviour
{
    public Animator achivmentAnim;
    public AchievementsData achivmentsData;
    public Image achivmentImage;
    public TMP_Text achivmentText;
    public SoundManager saundsManager;
    public AudioClip achivmentSaund;
    public SettingsData setingsData;
    private AudioSource audioSource => GetComponent<AudioSource>();

    public IEnumerator PlayAchievementAnimation(int achivmentNumber, float achiwmentWisionTyme)
    {
        if (achivmentsData.achivments[achivmentNumber].abgreatsIn != null)
        {
            achivmentImage.sprite = achivmentsData.achivments[achivmentNumber].abgreatsIn.ikon;
        }
        else
        {
            achivmentImage.sprite = achivmentsData.achivments[achivmentNumber].achivmentAnimsprite;
        }
        achivmentText.text = "Вы выполнили квест. (" + achivmentsData.achivments[achivmentNumber].achivmentDiscription + ")";

        AchivmentPanelOpenAnim();
        yield return new WaitForSeconds(achiwmentWisionTyme);
        AchivmentPanelCloseAnim();
    }

    public void AchivmentPanelOpenAnim()
    {
        saundsManager.PlaySaund(achivmentSaund, audioSource, setingsData.saundsValume);
        achivmentAnim.SetBool("AchivmentAnim", true);
    }
    public void AchivmentPanelCloseAnim()
    {
        achivmentAnim.SetBool("AchivmentAnim", false);
    }
}
