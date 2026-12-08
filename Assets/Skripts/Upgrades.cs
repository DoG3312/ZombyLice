using System.Collections.Generic;
using UnityEngine;

public class Upgrades : MonoBehaviour
{
    [SerializeField] List<Upgrade> ubgreats;
    Character character;
    private void Awake()
    {
        character = FindFirstObjectByType<Character>();
    }
    public void Equip(Upgrade UbgreatToEquip)
    {
        if (UbgreatToEquip == null) { return; }

        if (ubgreats == null)
        {
            ubgreats = new List<Upgrade>();
        }
        try
        {
            Upgrade nuUbgreatInstans = ScriptableObject.CreateInstance<Upgrade>();
            nuUbgreatInstans.Init(UbgreatToEquip.Name);
            nuUbgreatInstans.Stats.Sum(UbgreatToEquip.Stats);

            ubgreats.Add(nuUbgreatInstans);
            nuUbgreatInstans.Equip(character);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Ошибка при применении улучшения: " + e.Message);
        }
    }
    public void UpgradeUpgrade(UpgradeData ubgreatData)
    {
        if (ubgreatData == null || ubgreatData.ubgreat == null) { return; }

        Upgrade ubgreatToUbgreat = ubgreats.Find(id => id.Name == ubgreatData.ubgreat.Name);
        if (ubgreatToUbgreat == null)
        {
            Debug.LogWarning("Улучшение для апгрейда не найдено: " + ubgreatData.ubgreat.Name);
            return;
        }

        ubgreatToUbgreat.Unequip(character);
        ubgreatToUbgreat.Stats.Sum(ubgreatData.ubgreatStats);
        ubgreatToUbgreat.Equip(character);
    }
}
