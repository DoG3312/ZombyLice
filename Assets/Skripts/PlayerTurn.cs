using UnityEngine;

public class PlayerTurn : MonoBehaviour
{
    [SerializeField] DataContainer dataContainer;
    private float syze;
    private float rotZ;
    [SerializeField] private WeaponBase gun;
    private Vector3 deffernse;
    [SerializeField] private bool isPlayer;
    [SerializeField] private PlayerController plaer;
    [SerializeField] private Joystick joystick;

    private void Start()
    {
        plaer = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        if(plaer.Control == PlayerController.ControlType.Android)
        {
            joystick = GameObject.FindGameObjectWithTag("AtacJoystic").GetComponent<Joystick>();
        }
        
        if (isPlayer)
        {
            syze = dataContainer.selektedCharacter.stats.syze;
        }
        else
        {
            syze = dataContainer.selectedWepon.stats.syze;
        }
    }

    public void Update()
    {
        if (gun  == null && dataContainer.selektedCharacter.stats.notWepon == false)
        {
            GunInichialitheishon();
        }
        if (plaer.Control == PlayerController.ControlType.PC)
        {
            deffernse = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
            rotZ = Mathf.Atan2(deffernse.y, deffernse.x) * Mathf.Rad2Deg;
        }
        else if (plaer.Control == PlayerController.ControlType.Android && (Mathf.Abs(joystick.Horizontal) > 0.3f || Mathf.Abs(joystick.Vertical) > 0.3f))
        {
            rotZ = Mathf.Atan2(joystick.Vertical, joystick.Horizontal) * Mathf.Rad2Deg;
        }
        else if (plaer.Control == PlayerController.ControlType.Android && Mathf.Abs(joystick.Horizontal) < 0.3f && Mathf.Abs(joystick.Vertical) < 0.3f && dataContainer.selektedCharacter.stats.notWepon == false)
        {
            rotZ = gun.AimAngle;
        }

        Vector3 LokalSkael = Vector3.one;

        if (rotZ > 90 || rotZ < -90)
        {
            LokalSkael.y = syze;
            LokalSkael.x = -syze;
        }
        else
        {
            LokalSkael.y = syze;
            LokalSkael.x = +syze;
        }

        transform.localScale = LokalSkael;
    }

    private void GunInichialitheishon()
    {
        gun = FindFirstObjectByType<Gun>();
    }
}