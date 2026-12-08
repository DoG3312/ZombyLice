using UnityEngine;

public class Shotgun : WeaponBase
{
    public override void Shooting()
    {
        PlayShotSound();

        int pellets = Mathf.Max(1, SetWeaponStats.numberOfAtaks);
        float baseAngle = transform.eulerAngles.z;
        float spread = SetWeaponStats.spread;

        for (int i = 0; i < pellets; i++)
        {
            // Равномерный веер: от -spread до +spread.
            float t = pellets == 1 ? 0f : (float)i / (pellets - 1);
            float offset = Mathf.Lerp(-spread, spread, t);
            ShootBullet(baseAngle + offset);
        }
    }
}
