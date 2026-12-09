using UnityEngine;
using TMPro;

public class CharacterScript : MonoBehaviour
{
    gridManager gameGrid;

    private Movement movement;

    public cell CurrentCell => movement != null ? movement.CurrentCell : null;

    public Vector3 cameraOffset = new Vector3(0, 0, 0);

    public GameObject characterInfo;

    public string characterName;

    // gets characters postion on defines which cell it is on
    void Start()
    {
        gameGrid = FindAnyObjectByType<gridManager>();
        movement = GetComponent<Movement>();
        if (movement == null)
        {
            movement = gameObject.AddComponent<Movement>();
        }
        SetChatacterPos();
    }

    // gets characters postion on defines which cell it is on
    public void SetChatacterPos() 
    {
        if (gameGrid == null || gameGrid.size <= 0)
        {
            Debug.LogError("Character could not find a valid grid.", this);
            return;
        }

        cell currentCell = gameGrid.GetCellAtPosition(transform.position);
        if (currentCell == null)
        {
            Debug.LogError("Character is outside the grid.", this);
            return;
        }

        movement.SetCurrentCell(currentCell);
    }

    // pathfinding written by AI
    public bool MoveTo(cell destination)
    {
        return movement != null && movement.MoveTo(destination);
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
