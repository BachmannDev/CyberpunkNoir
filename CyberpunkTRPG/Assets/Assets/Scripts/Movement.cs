using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// written with the help of AI
public class Movement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private CapsuleCollider characterCollider;
    [SerializeField] private float halfWallColliderHeight = 0.4f;

    private float originalColliderHeight;
    private float originalColliderRadius;
    private Vector3 originalColliderCenter;
    private bool hasOriginalColliderDimensions;
    private bool hasHeightOffset;
    private float characterHeightOffset;

    private void Awake()
    {
        if (characterCollider == null)
        {
            characterCollider = GetComponent<CapsuleCollider>();
        }

        if (characterCollider == null)
        {
            characterCollider = GetComponentInChildren<CapsuleCollider>();
        }

        if (characterCollider != null)
        {
            originalColliderHeight = characterCollider.height;
            originalColliderRadius = characterCollider.radius;
            originalColliderCenter = characterCollider.center;
            hasOriginalColliderDimensions = characterCollider.direction == 1;

            if (!hasOriginalColliderDimensions)
            {
                Debug.LogWarning("Half-wall crouching requires a CapsuleCollider aligned to the Y axis.", this);
            }
        }
        else
        {
            Debug.LogWarning("No CapsuleCollider found; half-wall crouching is disabled.", this);
        }
    }

    public bool IsMoving { get; private set; }

    public bool FollowPath(List<cell> path, CharacterScript character)
    {
        if (IsMoving || path == null)
        {
            return false;
        }

        if (path.Count == 0)
        {
            return true;
        }

        StartCoroutine(MoveAlongPath(path, character));
        return true;
    }

    private IEnumerator MoveAlongPath(List<cell> path, CharacterScript character)
    {
        IsMoving = true;
        cell currentCell = character.CurrentCell;
        if (!hasHeightOffset)
        {
            characterHeightOffset = transform.position.y - currentCell.transform.position.y;
            hasHeightOffset = true;
        }

        SetHalfWallCollider(currentCell.isSlowing);

        foreach (cell nextCell in path)
        {
            bool crossingSlowCell = currentCell.isSlowing || nextCell.isSlowing;
            SetHalfWallCollider(crossingSlowCell);

            Vector3 targetPosition = nextCell.transform.position + Vector3.up * characterHeightOffset;
            float speed = Mathf.Max(0.01f, moveSpeed * (crossingSlowCell ? 0.5f : 1f));

            while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    speed * Time.deltaTime
                );
                yield return null;
            }

            transform.position = targetPosition;
            character.SetCurrentCell(nextCell);
            currentCell = nextCell;
            SetHalfWallCollider(currentCell.isSlowing);
        }

        IsMoving = false;
    }

    private void SetHalfWallCollider(bool vaulting)
    {
        if (!hasOriginalColliderDimensions)
        {
            return;
        }

        if (!vaulting)
        {
            characterCollider.height = originalColliderHeight;
            characterCollider.radius = originalColliderRadius;
            characterCollider.center = originalColliderCenter;
            return;
        }

        float shortenedHeight = Mathf.Min(halfWallColliderHeight, originalColliderHeight);
        characterCollider.height = shortenedHeight;
        characterCollider.radius = Mathf.Min(originalColliderRadius, shortenedHeight * 0.5f);
        characterCollider.center = originalColliderCenter +
            Vector3.up * ((originalColliderHeight - shortenedHeight) * 0.5f);
    }
}
