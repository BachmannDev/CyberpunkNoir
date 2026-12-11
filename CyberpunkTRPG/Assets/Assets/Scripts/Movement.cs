using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    public InputAction moveAction;
    public InputAction rotateRight;
    public InputAction rotateLeft;
    public float moveSpeed;
    private Quaternion targetRotation;
    [SerializeField] private float rotationSpeed = 180f;

    void Start() 
    {
        targetRotation = transform.rotation;
    }

    void OnEnable()
    {
        moveAction.Enable();
        rotateRight.Enable();
        rotateLeft.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        rotateRight.Disable();
        rotateLeft.Disable();
    }

    void Update() 
    {
        Vector2 moveVector = moveAction.ReadValue<Vector2>();
        Vector3 moveDirection = new Vector3(moveVector.x, /*here will eventually be the zoom value*/0.0f, moveVector.y);

        transform.Translate(moveDirection * moveSpeed * Time.deltaTime, Space.Self);

        if (rotateRight.triggered) 
        {
            targetRotation = Quaternion.AngleAxis(90f, Vector3.up) * targetRotation;
        }
        if (rotateLeft.triggered) 
        {
            targetRotation = Quaternion.AngleAxis(-90f, Vector3.up) * targetRotation;
        }


        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}
