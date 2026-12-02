using UnityEngine;

public class objectScript : MonoBehaviour
{
    gridManager gameGrid;

    private float posX;
    private float posY;

    private cell Cell;

    public Vector3 cameraOffset = new Vector3(0, 0, 0);

    public bool blocksMovement;

    // finds the postion of the object on the grid and sets it as the object on the cell it's on
    void Start()
    {
        gameGrid = FindAnyObjectByType<gridManager>();

        if (gameGrid == null || gameGrid.size <= 0)
        {
            Debug.LogError("Character could not find a valid grid.", this);
            return;
        }

        int posX = Mathf.RoundToInt(transform.position.x / gameGrid.size);
        int posY = Mathf.RoundToInt(transform.position.z / gameGrid.size);
        GameObject cellObject = gameGrid.GetCell(posX, posY);
        if (cellObject == null)
        {
            Debug.LogError("Character is outside the grid.", this);
            return;
        }

        Cell = cellObject.GetComponent<cell>();
        Cell.SetObject(this.gameObject);

        if (blocksMovement)
        {
            Cell.isBlockedByObject = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
