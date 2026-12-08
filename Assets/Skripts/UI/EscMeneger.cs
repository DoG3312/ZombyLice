using UnityEngine;

public class EscMeneger : MonoBehaviour
{
    [SerializeField] GameObject menuPanel;
    [SerializeField] GameObject WeponSpawn;
    [SerializeField] GameObject OpenMenuButton;
    [SerializeField] GameObject RunJoystick;
    [SerializeField] GameObject AtacJoystick;
    public PlayerController plaer;
    public GameObject plyerSpryte;
    PauseManager pausMeneger;
    LevelUpManager levlUpManeger;
    private void Awake()
    {
        plaer = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        if (plaer.Control == PlayerController.ControlType.PC)
        {
            OpenMenuButton.SetActive(false);
        }
        pausMeneger = GetComponent<PauseManager>();
        levlUpManeger = FindFirstObjectByType<LevelUpManager>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && levlUpManeger.IsBusy == false)
        {
            if (menuPanel.activeInHierarchy == false)
            {
                OpenMenu();
            }
            else
            {
                ResumeMenu();
            }
        }

    }
    public void ResumeMenu()
    {
        if (plaer.Control == PlayerController.ControlType.Android)
        {
            RunJoystick.SetActive(true);
            AtacJoystick.SetActive(true);
            OpenMenuButton.SetActive(true);
        }
        plyerSpryte.SetActive(true);
        pausMeneger.UnPausGame();
        menuPanel.SetActive(false);
        WeponSpawn.SetActive(true);
    }
    public void OpenMenu()
    {
        if (plaer.Control == PlayerController.ControlType.Android)
        {
            RunJoystick.SetActive(false);
            AtacJoystick.SetActive(false);
            OpenMenuButton.SetActive(false);
        }
        plyerSpryte = GameObject.FindWithTag("PlyerSpryt");
        if (plyerSpryte != null) { plyerSpryte.SetActive(false); }
        pausMeneger.PausGame();
        menuPanel.SetActive(true);
        WeponSpawn.SetActive(false);
    }

}
