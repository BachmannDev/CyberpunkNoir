using UnityEngine;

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

    //2D grid array
    private GameObject[,] grid;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        CreateGrid();
    }

    // Update is called once per frame
    void Update()
    {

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

        //create the grid
        for (int y = 0; y < width; y++)
        {
            for (int x = 0; x < height; x++)
            {
                grid[x,y] = Instantiate(cellPrefab, new Vector3 (x * size, 0, y * size), Quaternion.identity);
                grid[x,y].GetComponent<cell>().SetPos(x,y);
                grid[x,y].transform.parent = transform;
                grid[x,y].gameObject.name = "grid" + x.ToString() + " " + y.ToString();
            }
        }
    }
}
