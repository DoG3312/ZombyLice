using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class DataContainer : ScriptableObject
{
    public CharacterData selektedCharacter;
    public WeaponData selectedWepon;
    public List<UpgradeData> allUbgreats;

    public void SetSelectedCharacter(CharacterData character)
    {
        selektedCharacter = character;
    }
    public void SetSelectedWepon(WeaponData weponData)
    {
        selectedWepon = weponData;
    }
}
