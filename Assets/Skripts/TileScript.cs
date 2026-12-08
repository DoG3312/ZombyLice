using UnityEngine;

public class TileScript : MonoBehaviour
{
    [SerializeField] Vector2Int tilePosition;

    private void Start()
    {
        GetComponentInParent<WorldScrolling>().Add(gameObject,tilePosition);

        transform.position = new Vector3(-100, -100, 0);
    }
}
