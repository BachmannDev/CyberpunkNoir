using UnityEngine;
using TMPro;

public class gridManager : MonoBehaviour
{
    //grid width
    private int width = 20;

    //grid height
    private int height = 20;

    //cell size
    public int size = 1;

    //prefab for the grid cell
    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private GameObject cellInfo;
    [SerializeField] private TMP_Text cellName;
    [SerializeField] private TMP_Text cellObject;

    //2D grid array
    private GameObject[,] grid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CreateGrid();
    }

    private void CreateGrid()
    {
        //initialize the grid array
        grid = new GameObject[height, width];

        //check for prefab
        if (cellPrefab == null)
        {
            Debug.LogError("no prefab");
            return;
        }

        cellInfo.SetActive(false);

        //create the grid
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                grid[x,y] = Instantiate(cellPrefab, new Vector3 (x * size, 0, y * size), Quaternion.identity);
                cell gridCell = grid[x,y].GetComponent<cell>();
                gridCell.SetPos(x,y);
                gridCell.SetCellInfoUI(cellInfo, cellName, cellObject);
                grid[x,y].transform.parent = transform;
                grid[x,y].gameObject.name = "grid" + x.ToString() + " " + y.ToString();
            }
        }
    }

    public GameObject GetCell(int x, int y)
    {
        if (x < 0 || x >= width || y < 0 || y >= height)
        {
            return null;
        }

        return grid[x,y];
    }

    public cell GetCellAtPosition(Vector3 position)
    {
        if (size <= 0)
        {
            return null;
        }

        GameObject cellObject = GetCell(
            Mathf.RoundToInt(position.x / size),
            Mathf.RoundToInt(position.z / size)
        );
        return cellObject != null ? cellObject.GetComponent<cell>() : null;
    }
}
