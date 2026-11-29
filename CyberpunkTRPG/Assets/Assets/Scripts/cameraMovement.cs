using UnityEngine;
using UnityEngine.InputSystem;

public class cameraMovement : MonoBehaviour
{   
    public InputAction moveAction;
    public float moveSpeed;

    private InputManager inputManager;

    void Awake()
    {
        inputManager = FindAnyObjectByType<InputManager>();
    }

    void OnEnable()
    {
        moveAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
    }

    void Update()
    {
        if (Camera.main == null) return;

        Vector2 moveVector = moveAction.ReadValue<Vector2>();
        Vector3 moveDirection = new Vector3(moveVector.x, /*here will eventually be the zoom value*/0.0f, moveVector.y);

        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.Self);

        if (Keyboard.current.qKey.wasPressedThisFrame && !inputManager.isCameraFocused)
            {
                // Rotate 90 degrees counter-clockwise (left) around the Z axis
                transform.Rotate(0f, 90f, 0f, Space.World);
            }

        if (Keyboard.current.eKey.wasPressedThisFrame && !inputManager.isCameraFocused)
            {
                // Rotate 90 degrees clockwise (right) around the Z axis
                transform.Rotate(0f, -90f, 0f, Space.World);
            }
    }
}
