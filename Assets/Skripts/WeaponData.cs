using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WeaponStats
{
    public int Damage;
    public float TimeToAtac;
    public int numberOfAtaks;
    public float buletSkale;
    public float syze;
    public Vector3 weponSpawnPosition;
    public int ricochets;
    public float spread;

    public WeaponStats(int damage,float timtiatac,int numberOfAtaks,float buletSkale,float syze,Vector3 weponSpawnPosition, int ricochets,float spread)
    {
        this.Damage = damage;
        this.TimeToAtac = timtiatac;
        this.numberOfAtaks = numberOfAtaks;
        this.buletSkale = buletSkale;
        this.syze = syze;
        this.weponSpawnPosition = weponSpawnPosition;
        this.ricochets = ricochets;
        this.spread = spread;
    }
    public void Sum(WeaponStats weponUbgreatStats)
    {
        this.Damage += weponUbgreatStats.Damage;
        this.TimeToAtac += weponUbgreatStats.TimeToAtac;
        this.numberOfAtaks += weponUbgreatStats.numberOfAtaks;
        this.buletSkale += weponUbgreatStats.buletSkale;
        this.ricochets += weponUbgreatStats.ricochets;
        this.spread += weponUbgreatStats.spread;
    }
}


[CreateAssetMenu]
public class WeaponData : ScriptableObject
{
    public string Name;
    public WeaponStats stats;
    public GameObject weponBazePrefab;
    public List<UpgradeData> ubgreats;
    public WeaponType weponType;
    public void SetStats(int damage, float timeToAttack, int numberOfAtac,float buletSkale, float syze,Vector3 weponSpawnPosition,int ricoshets,float spread)
    {
        stats = new WeaponStats(damage, timeToAttack, numberOfAtac, buletSkale, syze, weponSpawnPosition,ricoshets,spread);
    }
}
