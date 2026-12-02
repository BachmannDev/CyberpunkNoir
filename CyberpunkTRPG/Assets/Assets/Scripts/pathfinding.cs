using System.Collections.Generic;
using UnityEngine;

// pathfinding written by AI
public class pathfinding : MonoBehaviour
{
    private gridManager gameGrid;
    private LineRenderer pathPreview;

    private static readonly Vector2Int[] NeighborOffsets =
    {
        new Vector2Int(-1, -1), new Vector2Int(-1, 0), new Vector2Int(-1, 1),
        new Vector2Int(0, -1),                           new Vector2Int(0, 1),
        new Vector2Int(1, -1),  new Vector2Int(1, 0),  new Vector2Int(1, 1)
    };

    private void Awake()
    {
        gameGrid = FindAnyObjectByType<gridManager>();
        CreatePathPreview();
    }

    private void CreatePathPreview()
    {
        GameObject previewObject = new GameObject("Path Preview");
        previewObject.transform.SetParent(transform, false);

        pathPreview = previewObject.AddComponent<LineRenderer>();
        pathPreview.useWorldSpace = true;
        pathPreview.positionCount = 0;
        pathPreview.startWidth = 0.06f;
        pathPreview.endWidth = 0.06f;
        pathPreview.numCapVertices = 4;
        pathPreview.numCornerVertices = 4;
        pathPreview.startColor = Color.cyan;
        pathPreview.endColor = Color.cyan;

        Shader lineShader = Shader.Find("Sprites/Default");
        if (lineShader != null)
        {
            pathPreview.material = new Material(lineShader);
        }
        else
        {
            Debug.LogWarning("Path preview could not find a line shader.", this);
            pathPreview.enabled = false;
        }
    }

    public void UpdatePathPreview(CharacterScript selectedCharacter, cell hoveredCell, bool cameraFocused)
    {
        if (pathPreview == null || cameraFocused || selectedCharacter == null || hoveredCell == null)
        {
            HidePathPreview();
            return;
        }

        Movement characterMovement = selectedCharacter.GetComponent<Movement>();
        cell startCell = selectedCharacter.CurrentCell;
        if (startCell == null || (characterMovement != null && characterMovement.IsMoving))
        {
            HidePathPreview();
            return;
        }

        List<cell> route = FindPath(startCell, hoveredCell, selectedCharacter.gameObject);
        if (route == null || route.Count == 0)
        {
            HidePathPreview();
            return;
        }

        pathPreview.positionCount = route.Count + 1;
        pathPreview.SetPosition(0, GetPreviewPoint(startCell));
        for (int i = 0; i < route.Count; i++)
        {
            pathPreview.SetPosition(i + 1, GetPreviewPoint(route[i]));
        }

        pathPreview.enabled = true;
    }

    public void HidePathPreview()
    {
        if (pathPreview != null)
        {
            pathPreview.positionCount = 0;
        }
    }

    private Vector3 GetPreviewPoint(cell tile)
    {
        return tile.transform.position + Vector3.up * 0.08f;
    }

    public List<cell> FindPath(Vector3 startPos, Vector3 targetPos, GameObject movingCharacter = null)
    {
        if (gameGrid == null || gameGrid.size <= 0)
        {
            return null;
        }

        int startX = Mathf.RoundToInt(startPos.x / gameGrid.size);
        int startY = Mathf.RoundToInt(startPos.z / gameGrid.size);
        int targetX = Mathf.RoundToInt(targetPos.x / gameGrid.size);
        int targetY = Mathf.RoundToInt(targetPos.z / gameGrid.size);

        GameObject startObject = gameGrid.GetCell(startX, startY);
        GameObject targetObject = gameGrid.GetCell(targetX, targetY);
        if (startObject == null || targetObject == null)
        {
            return null;
        }

        return FindPath(startObject.GetComponent<cell>(), targetObject.GetComponent<cell>(), movingCharacter);
    }

    public List<cell> FindPath(cell startCell, cell targetCell, GameObject movingCharacter = null)
    {
        if (gameGrid == null)
        {
            gameGrid = FindAnyObjectByType<gridManager>();
        }

        if (gameGrid == null || startCell == null || targetCell == null ||
            targetCell.isBlocked || targetCell.isBlockedByObject)
        {
            return null;
        }

        if (startCell == targetCell)
        {
            return new List<cell>();
        }

        var openSet = new List<cell> { startCell };
        var closedSet = new HashSet<cell>();
        var cameFrom = new Dictionary<cell, cell>();
        var gScore = new Dictionary<cell, float> { [startCell] = 0f };
        var fScore = new Dictionary<cell, float> { [startCell] = Heuristic(startCell, targetCell) };

        while (openSet.Count > 0)
        {
            cell current = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (fScore[openSet[i]] < fScore[current])
                {
                    current = openSet[i];
                }
            }

            if (current == targetCell)
            {
                return ReconstructPath(cameFrom, startCell, targetCell);
            }

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (Vector2Int offset in NeighborOffsets)
            {
                GameObject neighborObject = gameGrid.GetCell(current.posX + offset.x, current.posY + offset.y);
                if (neighborObject == null)
                {
                    continue;
                }

                cell neighbor = neighborObject.GetComponent<cell>();
                if (neighbor == null || closedSet.Contains(neighbor) || !CanEnter(neighbor, movingCharacter))
                {
                    continue;
                }

                bool diagonal = offset.x != 0 && offset.y != 0;
                if (diagonal && !CanMoveDiagonally(current, offset, movingCharacter))
                {
                    continue;
                }

                float stepCost = diagonal ? 1.41421356f : 1f;
                float tentativeGScore = gScore[current] + stepCost;
                if (gScore.TryGetValue(neighbor, out float knownGScore) && tentativeGScore >= knownGScore)
                {
                    continue;
                }

                cameFrom[neighbor] = current;
                gScore[neighbor] = tentativeGScore;
                fScore[neighbor] = tentativeGScore + Heuristic(neighbor, targetCell);
                if (!openSet.Contains(neighbor))
                {
                    openSet.Add(neighbor);
                }
            }
        }

        return null;
    }

    private bool CanMoveDiagonally(cell current, Vector2Int offset, GameObject movingCharacter)
    {
        GameObject horizontalObject = gameGrid.GetCell(current.posX + offset.x, current.posY);
        GameObject verticalObject = gameGrid.GetCell(current.posX, current.posY + offset.y);
        if (horizontalObject == null || verticalObject == null)
        {
            return false;
        }

        cell horizontalCell = horizontalObject.GetComponent<cell>();
        cell verticalCell = verticalObject.GetComponent<cell>();
        return CanEnter(horizontalCell, movingCharacter) && CanEnter(verticalCell, movingCharacter);
    }

    private bool CanEnter(cell tile, GameObject movingCharacter)
    {
        return tile != null && !tile.isBlocked && !tile.isBlockedByObject &&
            (tile.characterOnCell == null || tile.characterOnCell == movingCharacter);
    }

    private float Heuristic(cell from, cell to)
    {
        int dx = Mathf.Abs(from.posX - to.posX);
        int dy = Mathf.Abs(from.posY - to.posY);
        int diagonalSteps = Mathf.Min(dx, dy);
        int straightSteps = Mathf.Max(dx, dy) - diagonalSteps;
        return diagonalSteps * 1.41421356f + straightSteps;
    }

    private List<cell> ReconstructPath(Dictionary<cell, cell> cameFrom, cell startCell, cell targetCell)
    {
        var path = new List<cell>();
        cell current = targetCell;

        while (current != startCell)
        {
            path.Add(current);
            if (!cameFrom.TryGetValue(current, out current))
            {
                return null;
            }
        }

        path.Reverse();
        return path;
    }
}