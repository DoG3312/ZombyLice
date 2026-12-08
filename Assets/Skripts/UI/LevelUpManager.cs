using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpManager : MonoBehaviour
{
    [SerializeField] GameObject LewlUpWindou;
    [SerializeField] List<UpgradeButton> UbgreatButtons;
    [SerializeField] Text TextDescription;
    public PlayerTurn playerTurn;
    public GameObject gun;
    PauseManager pausMeneger;
    public bool IsBusy = false;

    private void Awake()
    {
        pausMeneger = GetComponent<PauseManager>();
    }

    private void Start()
    {
        playerTurn = FindFirstObjectByType<PlayerTurn>();
        HideButtons();
    }

    public void LewlUpWinsouOpen(List<UpgradeData> ubgreatDatas)
    {
        playerTurn.gameObject.SetActive(false);
        gun.SetActive(false);
        Clean();
        IsBusy = true;
        pausMeneger.PausGame();
        LewlUpWindou.SetActive(true);

        for (int i = 0; i < ubgreatDatas.Count; i++)
        {
            UbgreatButtons[i].gameObject.SetActive(true);
            UbgreatButtons[i].Set(ubgreatDatas[i]);
        }
    }

    public void OnMouseOver()
    {
        TextDescription.text = "";
    }

    public void Clean()
    {
        for (int i = 0; i < UbgreatButtons.Count; i++)
        {
            UbgreatButtons[i].Clean();
        }
    }

    public void Upgrade(int pressedButtonID)
    {
        GameManager.instance.GetPlayerTransform.GetComponent<LevelSystem>().Upgrade(pressedButtonID);
        LewlUpWindouClose();
    }

    public void LewlUpWindouClose()
    {
        playerTurn.gameObject.SetActive(true);
        gun.SetActive(true);
        HideButtons();
        IsBusy = false;
        pausMeneger.UnPausGame();
        LewlUpWindou.SetActive(false);
    }

    public void HideButtons()
    {
        for (int i = 0; i < UbgreatButtons.Count; i++)
        {
            UbgreatButtons[i].gameObject.SetActive(false);
        }
    }
}
