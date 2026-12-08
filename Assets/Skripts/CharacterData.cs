using System;
using UnityEngine;

[Serializable]
public class CharacterStats
{
    public int MaxHP;
    public int regen;
    public float sped;
    public float syze;
    public bool notWepon;
    public CharacterStats(int MaxHP, int regen, float sped, float syze, bool notWepon)
    {
        this.MaxHP = MaxHP;
        this.regen = regen;
        this.sped = sped;
        this.syze = syze;
        this.notWepon = notWepon;
    }
}

[CreateAssetMenu]
public class CharacterData : ScriptableObject
{
    public CharacterStats stats;
    public CharacterType characterType;
    public GameObject startingSprite;
    public WeaponData startingWepon;
}
