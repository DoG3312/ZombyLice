using UnityEngine;

public class MenuButtons : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject characterSelekton;
    public GameObject weponSelekton;
    public GameObject mapSelekton;
    public GameObject achivmentsPanel;

    public void OpenToTheCharacterSelektion()
    {
        if (characterSelekton != null) { characterSelekton.SetActive(true); }
    }
    public void CloseToTheCharacterSelektion()
    {
        if (characterSelekton != null) { characterSelekton.SetActive(false); }
    }
    public void OpenToTheMainMenu()
    {
        if (mainMenu != null) { mainMenu.SetActive(true); }
    }
    public void CloseToTheMainMenu()
    {
        if (mainMenu != null) { mainMenu.SetActive(false); }
    }
    public void OpenToTheWeponSelektion()
    {
        if (weponSelekton != null) { weponSelekton.SetActive(true); }
    }
    public void CloseToTheWeponSelektion()
    {
        if (weponSelekton != null) { weponSelekton.SetActive(false); }
    }
    public void OpenToTheMapSelektion()
    {
        if (mapSelekton != null) { mapSelekton.SetActive(true); }
    }
    public void CloseTheMapSelektion()
    {
        if (mapSelekton != null) { mapSelekton.SetActive(false); }
    }
    public void OpenToTheAchivments()
    {
        if (achivmentsPanel != null) { achivmentsPanel.SetActive(true); }
    }
    public void CloseToTheAchivments()
    {
        if (achivmentsPanel != null) { achivmentsPanel.SetActive(false); }
    }
}
