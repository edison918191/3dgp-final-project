using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int gridWidth = 5;
    [SerializeField] private int gridHeight = 9;
    [SerializeField] private Vector3 offset;
    [SerializeField] private LayerMask wallMask;
    [SerializeField] private LayerMask groundMask;
    [Min(0.1f), SerializeField] private float tileSize;

    private GridNode[,] nodeGrid;
    public float TileSize => tileSize;

    private void Awake()
    {
        ScanGrid();
    }

    public void GetCoords(Vector3 worldPosition, out int x, out int z)
    {
        Vector3 localPosition = worldPosition - transform.position;

        x = Mathf.FloorToInt(localPosition.x / tileSize);
        z = Mathf.FloorToInt(localPosition.z / tileSize);
    }

    public Vector3 GetPosition(int x, int z)
    {
        print(x);
        print(z);
        GridNode node = GetNode(x, z);
        return node.pos;
    }

    public GridNode GetNode(Vector3 pos)
    {
        GetCoords(pos, out int x, out int z);
        return GetNode(x, z);
    }

    public GridNode GetNode(int x, int z)
    {
        if (x < 0 || x >= gridWidth ||
        z < 0 || z >= gridHeight)
            return null;

        return nodeGrid[x, z];
    }

    public Vector3 GetNodePosition(GridNode node)
    {
        return GetPosition(node.x, node.z);
    }

    public int GetWidth() { return gridWidth; }

    public int GetHeight() { return gridHeight; }

    public float GetTileSize()
    {
        return tileSize;
    }

    private void ScanGrid()
    {
        nodeGrid = new GridNode[gridWidth, gridHeight];
        for (int x = 0; x < gridWidth; x++)
        {
            for (int z = 0; z < gridHeight; z++)
            {
                Vector3 center = new(x * tileSize + transform.position.x, 0f, z * tileSize + transform.position.z);

                GridNode node = new()
                {
                    x = x,
                    z = z,
                    pos = center
                };

                nodeGrid[x, z] = node;
            }
        }
    }

    private Vector3 GetGizmosCenter(int x, int z)
    {
        return new Vector3(x * tileSize + transform.position.x, transform.position.y, z * tileSize + transform.position.z);
    }

    private void OnDrawGizmosSelected()
    {
        // Visualize grid
        Gizmos.color = Color.cyan;
        for (int x = 0; x < gridWidth; x++)
        {
            for (int z = 0; z < gridHeight; z++)
            {
                Vector3 center = GetGizmosCenter(x, z);
                Gizmos.DrawWireCube(center, new Vector3(tileSize, 0f, tileSize));
            }
        }
    }
}