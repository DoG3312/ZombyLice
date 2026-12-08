using UnityEngine;

public class FuelPickup : MonoBehaviour
{
    [SerializeField] private int hilToPicap;
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Player")) { return; }

        Character character = collision.GetComponent<Character>();
        if (character == null) { return; }

        character.Heal(hilToPicap);
        Destroy(gameObject);
    }
}
