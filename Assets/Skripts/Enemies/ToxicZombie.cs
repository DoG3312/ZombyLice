using UnityEngine;

/// <summary>
/// Токсичный зомби: при смерти оставляет на месте токсичную лужу.
/// </summary>
public class ToxicZombie : EnemyBase
{
    [SerializeField] private GameObject toxicPuddel;
    [SerializeField] private Transform toxicSpawnTransform;

    protected override void OnDeath()
    {
        if (toxicPuddel == null) { return; }

        Vector3 spawnPosition = toxicSpawnTransform != null ? toxicSpawnTransform.position : transform.position;
        Instantiate(toxicPuddel, spawnPosition, Quaternion.identity);
    }
}
