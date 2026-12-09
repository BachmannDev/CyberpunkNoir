using UnityEngine;
using UnityEngine.InputSystem;

public class cameraMovement : MonoBehaviour
{   

    public InputAction moveAction;
    public float moveSpeed;
    [SerializeField] private float rotationSpeed = 180f;

    private InputManager inputManager;
    private Quaternion targetRotation;

    void Awake()
    {
        inputManager = FindAnyObjectByType<InputManager>();
        targetRotation = transform.rotation;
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

        if (inputManager != null && !inputManager.isCameraFocused)
        {
            if (Keyboard.current.qKey.wasPressedThisFrame)
            {
                targetRotation = Quaternion.AngleAxis(90f, Vector3.up) * targetRotation;
            }

            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                targetRotation = Quaternion.AngleAxis(-90f, Vector3.up) * targetRotation;
            }
        }

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}
