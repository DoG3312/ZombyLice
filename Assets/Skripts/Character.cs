using UnityEngine;
using UnityEngine.UI;

public class Character : DamageableBase, IUpgradable
{
    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject deathEffect;
    [SerializeField] private int helsRegen = 10;
    [SerializeField] private float regenTime = 2f;
    [SerializeField] private StatusBar hpBar;
    [SerializeField] private DataContainer dataContainer;
    [SerializeField] private Text helsText;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private bool isDamagReturn = false;
    [SerializeField] private float DamagReturnRotation;
    [SerializeField] private MachineCrusher mashinCrushing;

    private WeaponBase gun;
    private float rotatione;

    public MachineCrusher Crusher => mashinCrushing;

    public bool IsDamageReturnEnabled => isDamagReturn;

    void Start()
    {
        if (dataContainer.selectedWepon != null && dataContainer.selectedWepon.weponBazePrefab != null)
        {
            gun = dataContainer.selectedWepon.weponBazePrefab.GetComponent<WeaponBase>();
        }
        LoadSelectedCharacter(dataContainer.selektedCharacter);
        player = FindFirstObjectByType<PlayerController>();
        helsRegen = dataContainer.selektedCharacter.stats.regen;
        SetMaxHealth(dataContainer.selektedCharacter.stats.MaxHP);
        mashinCrushing = FindFirstObjectByType<MachineCrusher>();
    }

    public void LoadSelectedCharacter(CharacterData selectedData)
    {
        InitSprite(selectedData.startingSprite);
        if (dataContainer.selektedCharacter.stats.notWepon == false)
        {
            GetComponent<WeaponManager>().AddWepon(dataContainer.selectedWepon);
        }
    }

    public void InitSprite(GameObject Sprite)
    {
        GameObject AnimObgect = Instantiate(Sprite,transform);
        GetComponent<PlayerController>().SetAnimate(AnimObgect);
    }

    private void Update()
    {
        helsText.text = MaxHealth.ToString() + "/" + Health.ToString();
        if (IsDead) { return; }
        if (regenTime <= 0)
        {
            Heal(helsRegen);
            regenTime = 2;
        }
        else
        {
            regenTime -= Time.deltaTime;
        }
    }

    //Наследник добавляет свои эффекты и делегирует базовой логике (инкапсуляция HP в DamageableBase)
    public override void TakeDamage(int amount)
    {
        if (IsDead || amount <= 0) { return; }

        Instantiate(deathEffect, player.transform.position, Quaternion.identity);
        base.TakeDamage(amount);

        if (isDamagReturn && DamagReturnRotation > 0f)
        {
            for (rotatione = 0; rotatione < 360f; rotatione += DamagReturnRotation)
            {
                gun.SpawnBulletAttack(playerTransform.position, rotatione);
            }
        }
    }

    protected override void Die()
    {
        GetComponent<GameOverScript>().GameOwer();
    }

    protected override void OnHealthChanged()
    {
        hpBar.SetState(Health, MaxHealth);
    }

    //Улучшение игрока: здоровье, регенерация, «урон-возврат» (интерфейс IUpgradable).
    public void ApplyUpgrade(UpgradeData ubgreatData)
    {
        if (ubgreatData == null || ubgreatData.ubgreatStats == null) { return; }

        AddMaxHealth(ubgreatData.ubgreatStats.helsUp);
        AddRegen(ubgreatData.ubgreatStats.RegenerationUp);
        AddDamageReturnRotation(ubgreatData.ubgreatStats.returnRotation);
        if (ubgreatData.ubgreatStats.isDamagReturn)
        {
            EnableDamageReturn();
        }
    }

    public void AddRegen(int amount) => helsRegen += amount;

    public void AddDamageReturnRotation(float amount) => DamagReturnRotation += amount;

    public void EnableDamageReturn() => isDamagReturn = true;
}
