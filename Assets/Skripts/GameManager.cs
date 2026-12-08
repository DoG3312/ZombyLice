using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    [SerializeField] private GameObject bulet;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float rotatione;


    public Transform GetPlayerTransform => playerTransform;

    private void Awake()
    {
        instance = this; 
    }
    
}
