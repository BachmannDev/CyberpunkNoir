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
    private cell currentCell;
    private pathfinding pathfinder;
    private bool stopAfterNextCell;
    private Queue<cell> replacementPath;
    private bool hasReplacementPath;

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
    public cell CurrentCell => currentCell;
    public cell TargetCell { get; private set; }

    public void SetCurrentCell(cell nextCell)
    {
        if (currentCell != null && currentCell != nextCell)
        {
            currentCell.RemoveCharacter();
        }

        currentCell = nextCell;
        if (currentCell != null)
        {
            currentCell.SetCharacter(gameObject);
        }
    }

    public void RequestStopAfterNextCell()
    {
        if (IsMoving)
        {
            replacementPath = null;
            hasReplacementPath = false;
            stopAfterNextCell = true;
        }
    }

    public bool ReplaceRemainingPath(List<cell> path)
    {
        if (!IsMoving || path == null)
        {
            return false;
        }

        replacementPath = new Queue<cell>(path);
        hasReplacementPath = true;
        stopAfterNextCell = false;
        return true;
    }

    public bool MoveTo(cell destination)
    {
        if (currentCell == null || destination == null)
        {
            return false;
        }

        if (pathfinder == null)
        {
            pathfinder = FindAnyObjectByType<pathfinding>();
        }

        if (pathfinder == null)
        {
            Debug.LogError("No pathfinding component is available.", this);
            return false;
        }

        cell startCell = IsMoving ? TargetCell : currentCell;
        if (startCell == null)
        {
            return false;
        }

        List<cell> path = pathfinder.FindPath(startCell, destination, gameObject);
        if (path == null)
        {
            return false;
        }

        if (IsMoving)
        {
            return ReplaceRemainingPath(path);
        }

        if (path.Count == 0)
        {
            return true;
        }

        stopAfterNextCell = false;
        replacementPath = null;
        hasReplacementPath = false;
        StartCoroutine(MoveAlongPath(path));
        return true;
    }

    private IEnumerator MoveAlongPath(List<cell> path)
    {
        IsMoving = true;
        if (!hasHeightOffset)
        {
            characterHeightOffset = transform.position.y - currentCell.transform.position.y;
            hasHeightOffset = true;
        }

        SetHalfWallCollider(currentCell.isSlowing);

        Queue<cell> remainingPath = new Queue<cell>(path);
        while (remainingPath.Count > 0)
        {
            cell nextCell = remainingPath.Dequeue();
            TargetCell = nextCell;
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
            SetCurrentCell(nextCell);
            SetHalfWallCollider(currentCell.isSlowing);

            if (hasReplacementPath)
            {
                remainingPath = replacementPath;
                replacementPath = null;
                hasReplacementPath = false;
            }

            if (stopAfterNextCell && !currentCell.isSlowing)
            {
                break;
            }
        }

        TargetCell = null;
        replacementPath = null;
        hasReplacementPath = false;
        stopAfterNextCell = false;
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
