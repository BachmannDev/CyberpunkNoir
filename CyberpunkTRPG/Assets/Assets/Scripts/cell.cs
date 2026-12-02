using UnityEngine;
using TMPro;

public class cell : MonoBehaviour
{
    [SerializeField] public int posX;
    [SerializeField] public int posY;

    //whether the cell is the selected one or not
    public bool selected;

    //is the cell blocked by anything on to, meaning player can't move on it
    public string cellType;
    public bool isBlocked;
    public bool isBlockedByObject;

    public bool isSlowing;

    //is there any objects on the grid that the player can interact with
    public GameObject objectOnCell = null;

    public GameObject characterOnCell = null;

    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask halfWallLayer;

    public Material defaultMaterial;
    public Material selectedMaterial;

    [SerializeField] private GameObject cellInfo;
    [SerializeField] private TMP_Text cellName;
    [SerializeField] private TMP_Text cellObjectText;
    

    void Start() 
    {
        //checks if there is a wall on the cell, if true the cell is blocked and cannot be moved on
        if (Physics.CheckBox(transform.position, transform.lossyScale / 2f, transform.rotation, wallLayer)) 
        {
            cellType = "wall";
            isBlocked = true;
        }

        if (Physics.CheckBox(transform.position, transform.lossyScale / 2f, transform.rotation, halfWallLayer)) 
        {
            cellType = "halfwall";
            isSlowing = true;
        }
    }

    //sets the postion of the cell, run in gridManager when grid is created
    public void SetPos(int x, int y)
    {
        posX = x;
        posY = y;
    }

    //selects the cell, is run in InputManager on left click. changes material of the cell based on selected state
    public void cellSelected(bool selectState) 
    {
        if (selectState == true) 
        {
            selected = true;
            this.GetComponent<MeshRenderer>().material = selectedMaterial;

            if (characterOnCell != null) 
            {
                characterOnCell.GetComponent<CharacterScript>().CharacterSelected();
            }
        }
        else 
        {
            selected = false;
            this.GetComponent<MeshRenderer>().material = defaultMaterial;
        }
    }

    //set the object as the object on the cell, run initally on start in objectScript, but will be run whenever an object changes cell
    public void SetObject(GameObject cellObject) 
    {
        objectOnCell = cellObject;
    }
    public void RemoveObject() 
    {
        objectOnCell = null;
    }

    //set the character as the character on the cell, run initally on start in characterScript, but will be run whenever a character changes cell
    public void SetCharacter(GameObject character) 
    {
        characterOnCell = character;
    }
    public void RemoveCharacter() 
    {
        characterOnCell = null;
    }

    //assigns cell info object and tmp components when gridManager creates the grid
    public void SetCellInfoUI(GameObject infoPanel, TMP_Text nameText, TMP_Text objectText)
    {
        cellInfo = infoPanel;
        cellName = nameText;
        cellObjectText = objectText;
    }

    //uses the cell info object and tmp components set on grid creation to update the game UI to match which cell it's on
    public void UpdateCellInfo()
    {
        if (!cellInfo.activeSelf)
        {
            cellInfo.SetActive(true);
        }

        cellName.text = "X: " + posX.ToString() + " y: " + posY.ToString();

        switch (cellType)
        {
            case "wall":
                cellObjectText.text = "wall";
                break;
            case "halfwall":
                cellObjectText.text = "vaultable";
                break;
            default:
                cellObjectText.text = "";
                break;
        }
    }

    public void HideCellInfo()
    {
        cellInfo.SetActive(false);
    }
}
