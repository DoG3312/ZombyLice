using UnityEngine;

public class ParticleDestroyer : MonoBehaviour
{
    public float PartiklLifeTime;
    void Update()
    {
        if (PartiklLifeTime < 0)
        {
            Destroy(gameObject);
        }
        else
        {
            PartiklLifeTime -= Time.deltaTime;
        }
    }
}
