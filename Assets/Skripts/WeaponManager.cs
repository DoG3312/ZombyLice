using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] Transform weponObjecktContainer;
    public DataContainer dataContainer;
    public Character character;
    List<WeaponBase> wepons;

    public void Awake()
    {
        wepons = new List<WeaponBase>();
    }

    public void AddWepon(WeaponData weponData)
    {
        GameObject weponGameObject = Instantiate(weponData.weponBazePrefab, weponObjecktContainer);

        WeaponBase weponBase = weponGameObject.GetComponent<WeaponBase>();
        weponBase.SetData(weponData);
        wepons.Add(weponBase);

        LevelSystem levl = GetComponent<LevelSystem>();
        if (levl != null)
        {
            levl.AddAvailableUpgrades(weponData.ubgreats);
        }
    }

    public void UpgradeWeapon(UpgradeData ubgreatData)
    {
        WeaponBase weponToUbgred = wepons.Find(wd => wd.SetWeaponData == ubgreatData.weponData.selectedWepon);


        IUpgradable target = dataContainer.selektedCharacter.stats.notWepon == true
            ? (IUpgradable)character.Crusher : weponToUbgred;

        if (target != null)
        {
            target.ApplyUpgrade(ubgreatData);
        }
    }
}
