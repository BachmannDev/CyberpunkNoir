using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class CharacterScript : MonoBehaviour
{
    gridManager gameGrid;

    private cell Cell;
    private pathfinding pathfinder;
    private Movement movement;

    public cell CurrentCell => Cell;

    public Vector3 cameraOffset = new Vector3(0, 0, 0);


    public GameObject characterInfo;

    public string characterName;

    // gets characters postion on defines which cell it is on
    void Start()
    {
        gameGrid = FindAnyObjectByType<gridManager>();
        pathfinder = FindAnyObjectByType<pathfinding>();
        movement = GetComponent<Movement>();
        if (movement == null)
        {
            movement = gameObject.AddComponent<Movement>();
        }
        SetChatacterPos();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // gets characters postion on defines which cell it is on
    public void SetChatacterPos() 
    {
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
        Cell.SetCharacter(this.gameObject);
    }

    // pathfinding written by AI
    public bool MoveTo(cell destination)
    {
        if (Cell == null || destination == null || movement == null || movement.IsMoving)
        {
            return false;
        }

        if (pathfinder == null)
        {
            pathfinder = FindAnyObjectByType<pathfinding>();
        }

        if (pathfinder == null)
        {
            Debug.LogError("No pathfinding component is available.", this);
            return false;
        }

        List<cell> path = pathfinder.FindPath(Cell, destination, gameObject);
        if (path == null)
        {
            return false;
        }

        return movement.FollowPath(path, this);
    }

    public void SetCurrentCell(cell nextCell)
    {
        if (Cell != null && Cell != nextCell)
        {
            Cell.RemoveCharacter();
        }

        Cell = nextCell;
        Cell.SetCharacter(gameObject);
    }

    // selects the character and update game UI to reflect
    public void CharacterSelected() 
    {
        SetCharacterInfo(characterInfo);
    }

    // deselects the character and hides the UI
    public void DeselectCharacter()
    {
        characterInfo.SetActive(false);
    }

    //updates game UI to show which character is selected
    public void SetCharacterInfo(GameObject info) 
    {
        if (characterInfo.activeSelf == false) 
        {
            characterInfo.GetComponentInChildren<TMP_Text>().text = characterName;
            characterInfo.SetActive(true);
        }
    }
}
