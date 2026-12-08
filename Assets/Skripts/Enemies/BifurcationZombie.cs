using UnityEngine;

// Зомби, который при смерти делится на несколько частей.

public class BifurcationZombie : EnemyBase
{
    [SerializeField] private GameObject prefabHad;
    [SerializeField] private GameObject prefabNotHad;

    protected override void OnDeath()
    {
        if (prefabNotHad != null) { Instantiate(prefabNotHad, transform.position, Quaternion.identity); }
        if (prefabHad != null) { Instantiate(prefabHad, transform.position, Quaternion.identity); }
    }
}
