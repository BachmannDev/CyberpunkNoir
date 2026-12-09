using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputManager : MonoBehaviour
{
    //references to other scripts and layers
    gridManager gameGrid;
    pathfinding gamePathfinding;
    private CharacterScript playerCharacter;
    private bool playerSelected;
    private objectScript focusedObjectScript;
    [SerializeField] private LayerMask cellLayer;

    //cell variables needed to keep track of the current and previous cell selected
    private cell currentCell;
    private cell prevCell;

    //camera variables
    private Camera cam;
    public GameObject cameraRig;
    private Vector3 prevCameraPosition;
    private Coroutine cameraFocusCoroutine;
    public bool isCameraFocused;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        gameGrid = FindAnyObjectByType<gridManager>();
        gamePathfinding = FindAnyObjectByType<pathfinding>();
        if (gamePathfinding == null && gameGrid != null)
        {
            gamePathfinding = gameGrid.gameObject.AddComponent<pathfinding>();
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (cameraFocusCoroutine == null)
        {
            //checks if the mouse is hovering over a grid cell, and if so, selects it on left click and focuses the camera on right click
            cell mouseIsHovering = MouseHoveringCell();

            if (gamePathfinding != null && playerSelected && playerCharacter != null)
            {
                gamePathfinding.UpdatePathPreview(playerCharacter, mouseIsHovering, isCameraFocused);
            }


            //esc
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                HandleEsc();
            }

            
            if (isCameraFocused) return;
            //left click
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                HandleLeftClick(mouseIsHovering);
            }

            if (mouseIsHovering != null) 
            {
                //right click
                if (Mouse.current.rightButton.wasPressedThisFrame) 
                {
                    HandleRightClick(mouseIsHovering);
                }
            }
        }
        else
        {
            if (gamePathfinding != null)
            {
                gamePathfinding.HidePathPreview();
            }
        }
    }

    private void HandleEsc()
    {
        Movement playerMovement = playerSelected && playerCharacter != null
            ? playerCharacter.GetComponent<Movement>()
            : null;

        //if camera is focused it will only zoom out and not deslect cell and character
        if (isCameraFocused)
        {
            ZoomOut();
        }
        else if (playerMovement != null && playerMovement.IsMoving)
        {
            CancelFocusedObjectAction();
            playerMovement.RequestStopAfterNextCell();
        }
        else
        {
            DeselectCell();
            if (playerSelected && playerCharacter != null)
            {
                playerCharacter.DeselectCharacter();
                playerSelected = false;
                gamePathfinding.HidePathPreview();
            }
        }
    }

    private void HandleRightClick(cell mouseIsHovering) 
    {
        SelectCellOnClick(mouseIsHovering);
        //focusing the camera on the object on the hovered grid cell on right mouse click
        if (currentCell.objectOnCell != null)
        {
            focusObject();
        }
        // Moves a character to selected cell if a Character is selected and the cell isn't blocked
        else if (playerSelected && playerCharacter != null)
        {
            if (playerCharacter.MoveTo(mouseIsHovering))
            {
                CancelFocusedObjectAction();
            }
        }
    }

    private void HandleLeftClick(cell mouseIsHovering)
    {
        SelectCharacter();

        if (mouseIsHovering != null)
        {
            SelectCellOnClick(mouseIsHovering);
        }
    }

    private void CancelFocusedObjectAction()
    {
        if (focusedObjectScript != null)
        {
            focusedObjectScript.CancelPendingAction();
            focusedObjectScript = null;
        }
    }

    private void SelectCharacter() 
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        int playerLayer = LayerMask.NameToLayer("Player");
        if (playerLayer >= 0 && Physics.Raycast(ray, out RaycastHit hit, 100f, 1 << playerLayer))
        {
            CharacterScript clickedCharacter = hit.collider.GetComponentInParent<CharacterScript>();
            if (clickedCharacter != null)
            {
                playerCharacter = clickedCharacter;
                playerSelected = true;
                playerCharacter.CharacterSelected();
                DeselectCell();
                return;
            }
        }
    }

    //selects the grid cell that the mouse is hovering over, and deselects the previously selected cell. called in Update
    private void SelectCellOnClick(cell mouseIsHovering)
    {
        //stores prev cell
        if (currentCell != null) 
        {
            prevCell = currentCell;
        }
        
        currentCell = mouseIsHovering;

        //deselects prev cell
        if (prevCell != null)
        {
            prevCell.cellSelected(false);
        }

        //selects new cell and updates the UI info about the cell
        currentCell.cellSelected(true);
        currentCell.UpdateCellInfo();
    }

    //deslects current cell and hides the UI info
    private void DeselectCell()
    {
        if (currentCell != null)
        {
            currentCell.cellSelected(false);
            currentCell.HideCellInfo();
        }

        currentCell = null;
    }

    //focuses the camera on the object on the currently selected grid cell, if there is one. called in Update
    private void focusObject() 
    {
        if (!currentCell.objectOnCell || currentCell.isBlocked) return;

        //disables the camera movement script while the camera is focused on an object
        cameraRig.GetComponent<cameraMovement>().moveAction.Disable();

        //stores the previous camera position so it can be returned to when the camera is unfocused
        if (!isCameraFocused)
        {
            prevCameraPosition = cam.transform.position;
        }

        //gets the objectScript of the object on the currently selected grid cell, and uses its cameraOffset to determine where to move the camera to (written with help of AI)
        objectScript nextFocusedObject = currentCell.objectOnCell.GetComponent<objectScript>();
        if (focusedObjectScript != nextFocusedObject)
        {
            CancelFocusedObjectAction();
            focusedObjectScript = nextFocusedObject;
        }

        Vector3 cameraOffset = focusedObjectScript != null
            ? focusedObjectScript.cameraOffset
            : Vector3.zero;

        Vector3 targetPosition = currentCell.objectOnCell.transform.position
            + cam.transform.rotation * cameraOffset;

        if (cameraFocusCoroutine != null)
        {
            StopCoroutine(cameraFocusCoroutine);
        }

        //starts the camera movement coroutine
        cameraFocusCoroutine = StartCoroutine(MoveCameraToPosition(targetPosition));

        if (focusedObjectScript != null)
        {
            focusedObjectScript.SetObjectUIRotation();
            focusedObjectScript.objectUI.SetActive(true);
        }
    }

    //zooms out the camera from an object is called on esc in update
    public void ZoomOut() 
    {
        if (focusedObjectScript != null && focusedObjectScript.objectUI != null)
        {
            focusedObjectScript.objectUI.SetActive(false);
        }

        if (!isCameraFocused && cameraFocusCoroutine == null)
        {
            return;
        }

        //stops the camera corutine if it is not null so a new one can start
        if (cameraFocusCoroutine != null)
        {
            StopCoroutine(cameraFocusCoroutine);
        }

        cameraFocusCoroutine = StartCoroutine(MoveCameraToPosition(prevCameraPosition, true));
    }

    //coruotine which moves the camera to the target position over time, called in focusObject (written with help of AI)
    private IEnumerator MoveCameraToPosition(Vector3 targetPosition, bool returningFromFocus = false)
    {
        isCameraFocused = true;

        while (Vector3.Distance(cam.transform.position, targetPosition) > 0.01f)
        {
            cam.transform.position = Vector3.MoveTowards(
                cam.transform.position,
                targetPosition,
                20f * Time.deltaTime
            );

            yield return null;
        }

        cam.transform.position = targetPosition;
        cameraFocusCoroutine = null;
        if (returningFromFocus)
        {
            isCameraFocused = false;
            cameraRig.GetComponent<cameraMovement>().moveAction.Enable();
        }
    }

    //a raycast checking what gridcell is being hovered on by the mouse
    private cell MouseHoveringCell()
    {
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hitInfo, 100f, cellLayer))
        {
            return hitInfo.transform.GetComponent<cell>();
        }
        else
        {
            return null;
        }
    }
}
