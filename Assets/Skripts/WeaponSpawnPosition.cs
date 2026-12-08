using UnityEngine;

public class WeaponSpawnPosition : MonoBehaviour
{
    public DataContainer dataContainer;
    private void Awake()
    {
        if (dataContainer == null || dataContainer.selectedWepon == null) { return; }
        transform.localPosition = dataContainer.selectedWepon.stats.weponSpawnPosition;
    }
}
