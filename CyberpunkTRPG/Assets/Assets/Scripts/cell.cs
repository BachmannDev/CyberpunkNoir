using UnityEngine;

public class cell : MonoBehaviour
{
    [SerializeField] public int posX;
    [SerializeField] public int posY;

    //whether the cell is the selected one or not
    public bool selected;

    //is the cell blocked by anything on to, meaning player can't move on it
    public bool isBlocked;

    //is there any objects on the grid that the player can interact with
    public GameObject objectOnCell = null;

    [SerializeField] private LayerMask wallLayer;

    public Material defaultMaterial;
    public Material selectedMaterial;
    

    void Start() 
    {
        if (Physics.CheckBox(transform.position, transform.lossyScale / 2f, transform.rotation, wallLayer)) 
        {
            isBlocked = true;
        }
    }

    public void SetPos(int x, int y)
    {
        posX = x;
        posY = y;
    }

    //selects the cell, is run in InputManager
    public void cellSelected(bool selectState) 
    {
        if (selectState == true) 
        {
            selected = true;
            this.GetComponent<MeshRenderer>().material = selectedMaterial;
        }
        else 
        {
            selected = false;
            this.GetComponent<MeshRenderer>().material = defaultMaterial;
        }
    }

    //set the object on the grid as a child of the grid cell, so it can be used to determine what happens on the cell
    public void SetObject(GameObject cellObject) 
    {
        objectOnCell = cellObject;

        objectOnCell.transform.parent = transform;
    }
}
