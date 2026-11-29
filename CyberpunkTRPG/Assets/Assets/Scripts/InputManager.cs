using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class InputManager : MonoBehaviour
{
    gridManager gameGrid;
    objectScript gameObjectScript;
    private GameObject[] cellArray;
    [SerializeField] private LayerMask cellLayer;

    private cell currentCell;
    private cell prevCell;

    public GameObject cellInfo;
    public TMP_Text cellName;
    public TMP_Text cellObject;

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

        if (currentCell == null) 
        {
            cellInfo.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            DeselectCell();
        }

        cell mouseIsHovering = MouseHoveringCell();
        if (mouseIsHovering != null) 
        {
            //selecting the hovered grid cell on left mouse click
            if (isCameraFocused) return;
            if (Mouse.current.leftButton.wasPressedThisFrame) 
            {
                SelectCellOnClick(mouseIsHovering);
            }

            if (Mouse.current.rightButton.wasPressedThisFrame) 
            {
                SelectCellOnClick(mouseIsHovering);
                focusObject();
            }
        }
    }

    private void focusObject() 
    {
        if (!currentCell.objectOnCell || currentCell.isBlocked) return;

        cameraRig.GetComponent<cameraMovement>().moveAction.Disable();

        if (!isCameraFocused)
        {
            prevCameraPosition = cam.transform.position;
        }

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

        cameraFocusCoroutine = StartCoroutine(MoveCameraToPosition(targetPosition));
    }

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
    }

    private void SelectCellOnClick(cell mouseIsHovering)
    {
        if (currentCell != null) 
        {
            prevCell = currentCell;
        }
        
        currentCell = mouseIsHovering;

        if (prevCell != null)
        {
            prevCell.cellSelected(false);
        }

        currentCell.cellSelected(true);
        UpdateCellInfo(currentCell);
    }

    private void UpdateCellInfo(cell selectedCell)
    {
        if (!cellInfo.activeSelf)
        {
            cellInfo.SetActive(true);
        }

        cellName.text = "X: " + selectedCell.posX.ToString() + " y: " + selectedCell.posY.ToString();

        if (selectedCell.isBlocked)
        {
            cellObject.text = "blocked";
        }
        else if (selectedCell.objectOnCell)
        {
            cellObject.text = selectedCell.objectOnCell.gameObject.name;
        }
        else
        {
            cellObject.text = "";
        }
    }

    private void DeselectCell()
    {
        if (currentCell != null)
        {
            currentCell.cellSelected(false);
        }

        currentCell = null;
        cellInfo.SetActive(false);

        if (cameraRig.GetComponent<cameraMovement>().moveAction.enabled) return;
        isCameraFocused = false;
        cam.transform.position = prevCameraPosition;
        cameraRig.GetComponent<cameraMovement>().moveAction.Enable();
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
