using System.Collections.Generic;
using UnityEngine;

public class MachineCrusher : MonoBehaviour, IUpgradable
{
    [SerializeField] private int mashinCrusherDamag = 100;
    [SerializeField] private List<UpgradeData> ubgreatsToMashinCrasher;
    [SerializeField] private LevelSystem levl;

    private void Start()
    {
        levl = FindFirstObjectByType<LevelSystem>();
        levl.AddAvailableUpgrades(ubgreatsToMashinCrasher);
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Enemy")) { return; }

        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(mashinCrusherDamag);
        }
    }
    
    public void ApplyUpgrade(UpgradeData ubgreatData)
    {
        mashinCrusherDamag += ubgreatData.wepomUbgreatsStats.Damage;
    }
}
