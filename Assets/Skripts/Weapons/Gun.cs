using UnityEngine;

public class Gun : WeaponBase
{
    public override void Shooting()
    {
        PlayShotSound();
        for (int i = 0; i < SetWeaponStats.numberOfAtaks; i++)
        {
            float rotationZ = transform.eulerAngles.z + Random.Range(-SetWeaponStats.spread, SetWeaponStats.spread);
            ShootBullet(rotationZ);
        }
    }
}
