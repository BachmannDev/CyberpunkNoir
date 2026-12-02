using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputManager : MonoBehaviour
{
    //references to other scripts and layers
    gridManager gameGrid;
    objectScript gameObjectScript;
    pathfinding gamePathfinding;
    private CharacterScript selectedCharacter;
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
        gameObjectScript = FindAnyObjectByType<objectScript>();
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
            //deselects the cell and character on escape key press
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                //if camera is focused it will only zoom out and not deslect cell and character
                if (isCameraFocused)
                {
                    ZoomOut();
                }
                else
                {
                    DeselectCell();
                    if (selectedCharacter != null)
                    {
                        selectedCharacter.DeselectCharacter();
                        selectedCharacter = null;
                    }
                }
            }

            //checks if the mouse is hovering over a grid cell, and if so, selects it on left click and focuses the camera on right click
            cell mouseIsHovering = MouseHoveringCell();

            if (gamePathfinding != null)
            {
                gamePathfinding.UpdatePathPreview(selectedCharacter, mouseIsHovering, isCameraFocused);
            }

            if (mouseIsHovering != null) 
            {
                //selecting the hovered grid cell on left mouse click
                if (isCameraFocused) return;
                if (Mouse.current.leftButton.wasPressedThisFrame) 
                {
                    HandleLeftClick(mouseIsHovering);
                }

                if (Mouse.current.rightButton.wasPressedThisFrame) 
                {
                    SelectCellOnClick(mouseIsHovering);
                    //focusing the camera on the object on the hovered grid cell on right mouse click
                    if (currentCell.objectOnCell != null)
                    {
                        focusObject();
                    }
                    // Moves a character to selected cell if a Character is selected and the cell isn't blocked
                    else if (selectedCharacter != null)
                    {
                        selectedCharacter.MoveTo(mouseIsHovering);
                    }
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

    private void HandleLeftClick(cell mouseIsHovering)
    {
        // Selects the character on the cell if there is one, deselects other characters that were selected
        if (mouseIsHovering.characterOnCell != null)
        {
            CharacterScript clickedCharacter = mouseIsHovering.characterOnCell.GetComponent<CharacterScript>();
            if (selectedCharacter != null && selectedCharacter != clickedCharacter)
            {
                selectedCharacter.DeselectCharacter();
            }

            selectedCharacter = clickedCharacter;
            SelectCellOnClick(mouseIsHovering);
            return;
        }

        SelectCellOnClick(mouseIsHovering);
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
        objectScript focusedObject = currentCell.objectOnCell.GetComponent<objectScript>();
        Vector3 cameraOffset = focusedObject != null
            ? focusedObject.cameraOffset
            : Vector3.zero;

        Vector3 targetPosition = currentCell.objectOnCell.transform.position
            + cam.transform.rotation * cameraOffset;

        if (cameraFocusCoroutine != null)
        {
            StopCoroutine(cameraFocusCoroutine);
        }

        //starts the camera movement coroutine
        cameraFocusCoroutine = StartCoroutine(MoveCameraToPosition(targetPosition));
    }

    //zooms out the camera from an object is called on esc in update
    private void ZoomOut() 
    {
        //stops the camera corutine if it is not null so a new one can start
        if (cameraFocusCoroutine != null)
        {
            StopCoroutine(cameraFocusCoroutine);
        }

        cameraFocusCoroutine = StartCoroutine(MoveCameraToPosition(prevCameraPosition));

        //reenables camera movement
        isCameraFocused = false;
        cameraRig.GetComponent<cameraMovement>().moveAction.Enable();
    }

    //coruotine which moves the camera to the target position over time, called in focusObject (written with help of AI)
    private IEnumerator MoveCameraToPosition(Vector3 targetPosition)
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
