using UnityEngine;

public class StageProgress : MonoBehaviour
{
    [SerializeField] GameTimer tymer;

    public void Awake()
    {
        tymer = FindFirstObjectByType<GameTimer>();
    }

    [SerializeField] float progresTimeRate = 30f;
    [SerializeField] float progresPerSplit = 0.2f;

    public float Progress
    {
        get {
            return 1f + tymer.Time / progresTimeRate * progresPerSplit;
        }
        
    }
}
