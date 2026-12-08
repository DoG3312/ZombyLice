using UnityEngine;

public abstract class WeaponBase : MonoBehaviour, IUpgradable
{
    [SerializeField] private WeaponData weponData;
    [SerializeField] private float timer;
    [SerializeField] private Joystick joystick;
    [SerializeField] private WeaponStats weponStats;
    [SerializeField] private float weponSyze = 0.5f;
    [SerializeField] private AudioClip gunSaund;
    [SerializeField] private SettingsData setingsData;
    [SerializeField] private BulletEffect buletEfect;
    [SerializeField] private PlayerController plaer;
    [SerializeField] private float rotZ;

    [SerializeField] protected GameObject bulet;
    [SerializeField] protected Transform BuletTransform;
    [SerializeField] protected SoundManager saundsManager;

    private Vector3 deffernse;
    private GameObject zombi;
    private AudioSource audioSource => GetComponent<AudioSource>();

    public WeaponData SetWeaponData => weponData;
    //Характеристики оружия (только для чтения)
    public WeaponStats SetWeaponStats => weponStats;

    public float AimAngle => rotZ;

    protected virtual void Start()
    {
        plaer = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
        saundsManager = FindFirstObjectByType<SoundManager>();
        if (plaer.Control == PlayerController.ControlType.Android)
        {
            joystick = GameObject.FindGameObjectWithTag("AtacJoystic").GetComponent<Joystick>();
        }
    }

    public void Update()
    {
        if (plaer.Control == PlayerController.ControlType.PC)
        {
            deffernse = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
            rotZ = Mathf.Atan2(deffernse.y, deffernse.x) * Mathf.Rad2Deg;
        }
        else if (plaer.Control == PlayerController.ControlType.Android && (Mathf.Abs(joystick.Horizontal) > 0.3f || Mathf.Abs(joystick.Vertical) > 0.3f))
        {
            rotZ = Mathf.Atan2(joystick.Vertical, joystick.Horizontal) * Mathf.Rad2Deg;
        }
        else if (plaer.Control == PlayerController.ControlType.Android && Mathf.Abs(joystick.Horizontal) < 0.3f && Mathf.Abs(joystick.Vertical) < 0.3f)
        {
            GameObject[] objectsWithTag = GameObject.FindGameObjectsWithTag("Enemy");

            float nearestDistance = Mathf.Infinity;

            foreach (GameObject obj in objectsWithTag)
            {
                float distance = Vector2.Distance(plaer.gameObject.transform.position, obj.transform.position);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    zombi = obj;
                }
            }

            if (zombi != null)
            {
                Vector3 targetDirection = zombi.transform.position - plaer.gameObject.transform.position;
                rotZ = Mathf.Atan2(targetDirection.y, targetDirection.x) * Mathf.Rad2Deg;
            }
        }

        transform.rotation = Quaternion.Euler(0f, 0f, rotZ);

        Vector3 LokalSkael = Vector3.one;

        if (rotZ > 90 || rotZ < -90)
        {
            LokalSkael.y = -weponSyze;
            LokalSkael.x = -weponSyze;
        }
        else
        {
            LokalSkael.y = +weponSyze;
            LokalSkael.x = +weponSyze;
        }

        transform.localScale = LokalSkael;
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            if (Input.GetKey(KeyCode.Mouse0) && plaer.Control == PlayerController.ControlType.PC)
            {
                Shooting();
                timer = weponStats.TimeToAtac;
            }
            else if (plaer.Control == PlayerController.ControlType.Android)
            {
                if (joystick.Horizontal != 0 || joystick.Vertical != 0)
                {
                    Shooting();
                    timer = weponStats.TimeToAtac;
                }
            }
        }
    }

    protected void PlayShotSound()
    {
        if (saundsManager != null)
        {
            saundsManager.PlaySaund(gunSaund, audioSource, setingsData.saundsValume);
        }
    }

    protected void ShootBullet(float angle)
    {
        GameObject buletObject = Instantiate(bulet, BuletTransform.position, Quaternion.Euler(0, 0, angle));
        buletObject.transform.localScale = new Vector3(weponStats.buletSkale, weponStats.buletSkale, 1f);

        Bullet bulett = buletObject.GetComponent<Bullet>();
        bulett.SetBulletStats(buletEfect, weponStats.Damage, weponStats.ricochets);
    }

    public void SpawnBulletAttack(Vector3 position, float angle)
    {
        if (bulet == null) { return; }
        Instantiate(bulet, position, Quaternion.Euler(0f, 0f, angle));
    }

    public void ApplyUpgrade(UpgradeData ubgreatData)
    {
        weponStats.Sum(ubgreatData.wepomUbgreatsStats);
        if (ubgreatData.buletEfect != BulletEffect.NormalBullet)
        {
            buletEfect = ubgreatData.buletEfect;
        }
    }

    public virtual void SetData(WeaponData wd)
    {
        weponData = wd;

        weponStats = new WeaponStats(wd.stats.Damage, wd.stats.TimeToAtac,wd.stats.numberOfAtaks,wd.stats.buletSkale,wd.stats.syze,wd.stats.weponSpawnPosition,wd.stats.ricochets,wd.stats.spread);
    }

    public abstract void Shooting();
}
