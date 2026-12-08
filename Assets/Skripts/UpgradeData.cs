using System.Collections.Generic;
using UnityEngine;

public enum UpgradeType
{
    AddWeaponUpgrade,
    WeaponUpgrade,
    UpgradeUnlock,
    UpgradeUpgrade,
    MachineCrusherUpgrade
}
[CreateAssetMenu]
public class UpgradeData : ScriptableObject
{
    public UpgradeType ubgreatType;
    public BulletEffect buletEfect;
    public string Name;
    public string Description;
    public Sprite ikon;

    public DataContainer weponData;
    public WeaponStats wepomUbgreatsStats;
    public List<UpgradeData> ubgreatTre;

    public Upgrade ubgreat;
    public UpgradeStats ubgreatStats;
}

