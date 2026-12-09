using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class objectScript : MonoBehaviour
{
    gridManager gameGrid;
    pathfinding pathfinding;
    InputManager inputManager;

    private cell Cell;

    public Vector3 cameraOffset = new Vector3(0, 0, 0);

    public GameObject objectUI;
    public GameObject objectUIContainer;
    public GameObject actionUI;
    public string objectType;
    private string[] objectActions;

    private GameObject playerCharacter;

    [SerializeField] private cameraMovement camRig;

    public bool blocksMovement;

    // finds the postion of the object on the grid and sets it as the object on the cell it's on
    void Start()
    {
        pathfinding = FindAnyObjectByType<pathfinding>();
        inputManager = FindAnyObjectByType<InputManager>();
        SetInfo();

        SetUIActions();
    }

    private void SetInfo() 
    {
        gameGrid = FindAnyObjectByType<gridManager>();
        camRig = FindAnyObjectByType<cameraMovement>();

        if (gameGrid == null || gameGrid.size <= 0)
        {
            Debug.LogError("Character could not find a valid grid.", this);
            return;
        }

        Cell = gameGrid.GetCellAtPosition(transform.position);
        if (Cell == null)
        {
            Debug.LogError("Character is outside the grid.", this);
            return;
        }

        Cell.SetObject(this.gameObject);

        if (blocksMovement)
        {
            Cell.isBlockedByObject = true;
        }

        int playerLayer = LayerMask.NameToLayer("Player");
        foreach (CharacterScript character in Object.FindObjectsByType<CharacterScript>())
        {
            if (character.gameObject.layer == playerLayer)
            {
                playerCharacter = character.gameObject;
                break;
            }
        }
    }

    private void SetUIActions() 
    {
        switch (objectType)
        {
            default:
                objectActions = new string[] {"Move", "Pick Up" };
                break;
        }

        if (objectUIContainer == null) return;

        foreach (string action in objectActions)
        {
            GameObject actionButtonUI = Instantiate(actionUI, objectUIContainer.transform);
            actionButtonUI.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = action;
            Button button = actionButtonUI.GetComponentInChildren<Button>();

            switch (action)
            {
                case "Move":
                    button.onClick.AddListener(() => MoveAdjacentTo());
                    break;
                case "Pick Up":
                    button.onClick.AddListener(() => StartCoroutine(PickUpObject()));
                    break;
                default:
                    Debug.LogWarning("No action defined for: " + action);
                    break;
            }
        }
    }

    private IEnumerator PickUpObject() 
    {;
        if (!MoveAdjacentTo())
        {
            yield break;
        }

        Movement characterMovement = playerCharacter.GetComponent<Movement>();
        while (characterMovement != null && characterMovement.IsMoving) yield return null;
        gameGrid.GetCellAtPosition(transform.position).SetObject(null);
        Object.Destroy(gameObject);
        Debug.Log("picked up " + gameObject.name);
    }

    private bool MoveAdjacentTo()
    {
        if (playerCharacter == null || pathfinding == null || inputManager == null)
        {
            return false;
        }

        cell destination = pathfinding.FindNearestAdjacentCell(gameObject, playerCharacter.GetComponent<CharacterScript>());
        if (destination == null)
        {
            return false;
        }

        inputManager.ZoomOut();
        return playerCharacter.GetComponent<CharacterScript>().MoveTo(destination);
    }

    public void CancelPendingAction()
    {
        StopAllCoroutines();
    }

    public void SetObjectUIRotation()
    {
        if (objectUI != null)
        {
            float rotationY = camRig.transform.eulerAngles.y;

            objectUI.transform.rotation = Quaternion.Euler(55, rotationY, 0);
            
            switch (rotationY)
            {
                case 0:
                    objectUI.transform.localPosition = new Vector3(0, 1.25f, 1f);
                    break;
                case 90:
                    objectUI.transform.localPosition = new Vector3(1f, 1.25f, 0);
                    break;
                case 180:
                    objectUI.transform.localPosition = new Vector3(0, 1.25f, -1f);
                    break;
                case 270:
                    objectUI.transform.localPosition = new Vector3(-1f, 1.25f, 0);
                    break;
                default:
                    objectUI.transform.localPosition = new Vector3(0, 0, 0.5f);
                    break;
            }
        }
    }
}
