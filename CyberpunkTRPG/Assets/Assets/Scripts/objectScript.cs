using UnityEngine;

public class objectScript : MonoBehaviour
{
    gridManager gameGrid;

    private float posX;
    private float posY;

    private cell Cell;

    public Vector3 cameraOffset = new Vector3(0, 0, 0);

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameGrid = FindAnyObjectByType<gridManager>();

        posX = transform.position.x / gameGrid.size;
        posY = transform.position.z / gameGrid.size;

        Cell = GameObject.Find("grid" + posX.ToString() + " " + posY.ToString()).GetComponent<cell>();
        Cell.SetObject(this.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
