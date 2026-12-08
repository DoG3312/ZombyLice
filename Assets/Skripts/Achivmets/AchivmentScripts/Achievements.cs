using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Achievements : MonoBehaviour
{
    public AchievementsData achivmentsData;
    public List<GameObject> textMeshProObjects = new List<GameObject>();

    [SerializeField] GameObject achivmentsPanel;
    [SerializeField] Transform achivmentsPanelTransform;

    [SerializeField] GameObject chekMarkTrue;
    [SerializeField] GameObject chekMarkFalse;
    [SerializeField] GameObject chekMarkPanel;

    [SerializeField] GameObject achivmentTextPrefab;


    private void Start()
    {
        for (int i = 0; i < achivmentsData.achivments.Count; i++)
        {
            GameObject achivmentText = Instantiate(achivmentTextPrefab, achivmentsPanel.transform);
            achivmentText.transform.SetParent(achivmentsPanel.transform);

            textMeshProObjects.Add(achivmentText); 

            if (achivmentsData.achivments[i].isDone.IsDone == true)
            {
                GameObject achivmentChekMarkTrue = Instantiate(chekMarkTrue, chekMarkPanel.transform);
                achivmentChekMarkTrue.transform.SetParent(chekMarkPanel.transform);
            }
            else
            {
                GameObject achivmentChekMarkFalse = Instantiate(chekMarkFalse, chekMarkPanel.transform);
                achivmentChekMarkFalse.transform.SetParent(chekMarkPanel.transform);
            }
        }

        RenderAchievementText();
    }
    
    private void RenderAchievementText()
    {
        for (int i = 0; i < textMeshProObjects.Count; i++)
        {
            TMP_Text textMeshPro = textMeshProObjects[i].GetComponent<TMP_Text>();
            textMeshPro.text =  " " + (i + 1) + "." + achivmentsData.achivments[i].achivmentDiscription;
        }
    }
}
