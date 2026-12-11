using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InputManager : MonoBehaviour
{
    //references to other scripts and layers
    private CharacterScript playerCharacter;
    private objectScript focusedObjectScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void HandleEsc()
    {

    }

    private void HandleRightClick() 
    {

    }

    private void HandleLeftClick()
    {

    }

    private void CancelFocusedObjectAction()
    {
        if (focusedObjectScript != null)
        {
            focusedObjectScript.CancelPendingAction();
            focusedObjectScript = null;
        }
    }

    private void focusObject() 
    {

    }

    //zooms out the camera from an object is called on esc in update
    /*public void ZoomOut() 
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
    }*/
}
