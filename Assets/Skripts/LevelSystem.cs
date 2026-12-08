using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LevelSystem : MonoBehaviour
{
    [SerializeField] private int lv;
    [SerializeField] private Text levl;
    private bool notLevlUp = false;

    [SerializeField] private float MaxXP;
    [SerializeField] private float XP;

    /// <summary>Текущий опыт.</summary>
    public float Experience => XP;
    /// <summary>Опыт, нужный для следующего уровня.</summary>
    public float MaxExperience => MaxXP;
    /// <summary>Текущий уровень.</summary>
    public int Level => lv;

    [SerializeField] private Text description;
    [SerializeField] private LevelUpManager levlUpMeneger;
    [SerializeField] private StatusBar xpBar;
    [SerializeField] private WeaponManager weponMeneger;
    [SerializeField] private Character character;

    [SerializeField] List<UpgradeData> ubgreats;
    List<UpgradeData> selecktUbgreats;

    [SerializeField] List<UpgradeData> asquaerUbgreats;

    Upgrades Upgrades;
    [FormerlySerializedAs("UbgreatsUnStart")]
    [SerializeField] List<UpgradeData> UpgradesUnStart;

    void Awake()
    {

        xpBar = FindFirstObjectByType<StatusBar>();
        weponMeneger = GetComponent<WeaponManager>();
        levlUpMeneger = FindFirstObjectByType<LevelUpManager>();
        Upgrades = GetComponent<Upgrades>();
    }
    void Update()
    {
        levl.text = "Level" + " " + lv.ToString();
        xpBar.XPSetState(XP, MaxXP);
        if (XP > MaxXP)
        {
            LevlUp();
        }

    }
    public void Upgrade(int selektedUbgreatID)
    {
        UpgradeData ubgreatData = selecktUbgreats[selektedUbgreatID];
        if (asquaerUbgreats == null) { asquaerUbgreats = new List<UpgradeData>(); }

        switch (ubgreatData.ubgreatType)
        {
            case UpgradeType.AddWeaponUpgrade:
                weponMeneger.AddWepon(ubgreatData.weponData.selectedWepon);
                break;
            case UpgradeType.WeaponUpgrade:
                weponMeneger.UpgradeWeapon(ubgreatData);
                AddAvailableUpgrades(ubgreatData.ubgreatTre);
                break;
            case UpgradeType.UpgradeUnlock:
                Upgrades.Equip(ubgreatData.ubgreat);
                AddAvailableUpgrades(ubgreatData.ubgreat.Upgrades);
                break;
            case UpgradeType.UpgradeUpgrade:
                Upgrades.UpgradeUpgrade(ubgreatData);
                weponMeneger.UpgradeWeapon(ubgreatData);
                break;
            case UpgradeType.MachineCrusherUpgrade:
                character.Crusher.ApplyUpgrade(ubgreatData);
                AddAvailableUpgrades(ubgreatData.ubgreatTre);
                break;
        }
        asquaerUbgreats.Add(ubgreatData);
        ubgreats.Remove(ubgreatData);
    }
    public void LevlUp()
    {
        XP = 0;
        MaxXP = MaxXP * (100 + 30) / 100;
        lv++;
        if (ubgreats.Count <= 0 || notLevlUp)
        {
            return;
        }
        if (selecktUbgreats == null) { selecktUbgreats = new List<UpgradeData>(); }
        selecktUbgreats.Clear();
        selecktUbgreats.AddRange(GetRandomUpgrades(4));


        levlUpMeneger.LewlUpWinsouOpen(selecktUbgreats);
    }

    
    public void AddXP(float amount)
    {
        if (amount <= 0f) { return; }
        XP += amount;
    }
    public List<UpgradeData> GetRandomUpgrades(int count)
    {
        List<UpgradeData> result = new List<UpgradeData>();
        List<UpgradeData> pool = new List<UpgradeData>(ubgreats);

        count = Mathf.Min(count, pool.Count);
        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, pool.Count);
            result.Add(pool[index]);
            pool.RemoveAt(index);
        }
        return result;
    }
    public void AddAvailableUpgrades(List<UpgradeData> AddUbgreats)
    {
        if (AddUbgreats == null) { return; }
        this.ubgreats.AddRange(AddUbgreats);
    }
    private void Start()
    {
        AddAvailableUpgrades(UpgradesUnStart);
    }
    public void DisablingLevelUps()
    {
        notLevlUp = true;
    }
}
    



