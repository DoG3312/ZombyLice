using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class UpgradeStats 
{
    public int helsUp;
    public int RegenerationUp;
    public float returnRotation;
    public bool isDamagReturn;

    public void Sum(UpgradeStats ubgreatStats)
    {
        
        returnRotation += ubgreatStats.returnRotation;
        helsUp += ubgreatStats.helsUp;
        RegenerationUp += ubgreatStats.RegenerationUp;
        if (isDamagReturn == false)
        {
            isDamagReturn = ubgreatStats.isDamagReturn;
        }
    }
}

[CreateAssetMenu]
public class Upgrade : ScriptableObject
{
    public string Name;
    public UpgradeStats Stats;
    [FormerlySerializedAs("Ubgreats")]
    public List<UpgradeData> Upgrades;

    public void Init(string Name)
    {
        this.Name = Name;
        Stats = new UpgradeStats();
        Upgrades = new List<UpgradeData>();
    }

    public void Equip(Character hp)
    {
        hp.AddDamageReturnRotation(Stats.returnRotation);
        hp.AddMaxHealth(Stats.helsUp);
        hp.AddRegen(Stats.RegenerationUp);
        if (!hp.IsDamageReturnEnabled && Stats.isDamagReturn)
        {
            hp.EnableDamageReturn();
        }
    }
    public void Unequip(Character hp)
    {
        hp.AddMaxHealth(-Stats.helsUp);
        hp.AddRegen(-Stats.RegenerationUp);
        hp.AddDamageReturnRotation(-Stats.returnRotation);
    }

}
