using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class objectScript : MonoBehaviour
{
    InputManager inputManager;

    public Vector3 cameraOffset = new Vector3(0, 0, 0);

    public GameObject objectUI;
    public GameObject objectUIContainer;
    public GameObject actionUI;
    public string objectType;
    private string[] objectActions;

    //camera variables
    private Camera cam;
    private Vector3 prevCameraPosition;
    public bool isCameraFocused;

    // finds the postion of the object on the grid and sets it as the object on the cell it's on
    void Start()
    {
        cam = Camera.main;

        inputManager = FindAnyObjectByType<InputManager>();

        SetUIActions();
    }

    private void SetUIActions() 
    {
        switch (objectType)
        {
            default:
                objectActions = new string[] {"Destroy", "Pick Up" };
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
                case "Destroy":
                    button.onClick.AddListener(() => Object.Destroy(this));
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
    {
        yield break;
    }

    public void CancelPendingAction()
    {
        StopAllCoroutines();
    }

    public void SetObjectUIRotation()
    {
        if (objectUI != null)
        {
            float rotationY = Camera.main.transform.eulerAngles.y;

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

    public void CameraToObject(Vector3 target) 
    {
        StartCoroutine(MoveCameraToPosition(target));
    }

    //coruotine which moves the camera to the target position over time, called in focusObject
    private IEnumerator MoveCameraToPosition(Vector3 targetPosition, bool returningFromFocus = false)
    {
        Debug.Log("move");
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
        if (returningFromFocus)
        {
            isCameraFocused = false;
        }
    }
}
