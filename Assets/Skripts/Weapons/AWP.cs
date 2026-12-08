using UnityEngine;

public class AWP : WeaponBase
{
    public override void Shooting()
    {
        PlayShotSound();
        ShootBullet(transform.eulerAngles.z);
    }
}
