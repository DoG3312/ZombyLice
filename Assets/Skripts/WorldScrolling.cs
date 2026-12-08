using UnityEngine;


public class WorldScrolling : MonoBehaviour
{
    [SerializeField] Transform PlaerTransform;
    Vector2Int CurentTilePosition = new Vector2Int(0,0);
    Vector2Int onTielGridPlayerPosition;
    [SerializeField] Vector2Int PlayerTilePosition;
    [SerializeField] float tileSize = 35f;
    GameObject[,] grauntTiels;

    [SerializeField] int GrauntTileHorizontalCount;
    [SerializeField] int GrauntTileVertecalCount;

    [SerializeField] int fildOfVisionHight = 3 ;
    [SerializeField] int fildOfVisionWidt = 3 ;
    private void Awake()
    {
        grauntTiels = new GameObject[GrauntTileHorizontalCount,GrauntTileVertecalCount];
    }

    private void Start()
    {
        UbdateTilesOnSkrin();
    }

    private void Update()
    {
        PlayerTilePosition.x =(int) (PlaerTransform.position.x / tileSize);
        PlayerTilePosition.y = (int) (PlaerTransform.position.y / tileSize);

        PlayerTilePosition.x -= PlaerTransform.position.x < 0 ? 1 : 0;
        PlayerTilePosition.y -= PlaerTransform.position.y < 0 ? 1 : 0;

        if (CurentTilePosition != PlayerTilePosition)
        {
            CurentTilePosition = PlayerTilePosition;
            onTielGridPlayerPosition.x = CalculateOnAxisPosition(onTielGridPlayerPosition.x, true);
            onTielGridPlayerPosition.y = CalculateOnAxisPosition(onTielGridPlayerPosition.y, false);
            UbdateTilesOnSkrin();
        }
    }
    private void UbdateTilesOnSkrin()
    {
        for (int pov_x = -(fildOfVisionWidt/2); pov_x <= fildOfVisionWidt/2; pov_x++)
        {
            for (int pov_y = -(fildOfVisionHight / 2); pov_y <= fildOfVisionHight/2; pov_y++)
            {
                int TielToUbdate_x = CalculateOnAxisPosition(PlayerTilePosition.x + pov_x,true);
                int TielToUbdate_y = CalculateOnAxisPosition(PlayerTilePosition.y + pov_y,false );

                GameObject tile = grauntTiels[TielToUbdate_x,TielToUbdate_y];
                tile.transform.position = CalculateTilePosition(PlayerTilePosition.x+pov_x,PlayerTilePosition.y+pov_y);
            }
        }
    }
    private Vector3 CalculateTilePosition(int x, int y)
    {
        return new Vector3 (x * tileSize, y * tileSize, 0f);
    }
    private int CalculateOnAxisPosition(float currentValue, bool horizontal)
    {
        if (horizontal)
        {
            if (currentValue >= 0)
            {
                currentValue = currentValue % GrauntTileHorizontalCount;
            }
            else
            {
                currentValue += 1;
                currentValue = GrauntTileHorizontalCount - 1 + currentValue % GrauntTileHorizontalCount;
            }
        }
        else
        {
            if (currentValue >= 0)
            {
                currentValue = currentValue % GrauntTileVertecalCount;
            }
            else
            {
                currentValue += 1;
                currentValue = GrauntTileVertecalCount - 1 + currentValue % GrauntTileVertecalCount;
            }
        }
        return (int) currentValue;
    }
    public void Add(GameObject TilegameObject,Vector2Int TielPosition)
    {
        grauntTiels[TielPosition.x,TielPosition.y] = TilegameObject;
    }
}
