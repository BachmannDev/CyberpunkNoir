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
        bool isMoving = characterMovement != null && characterMovement.IsMoving;
        cell startCell = isMoving ? characterMovement.TargetCell : selectedCharacter.CurrentCell;
        if (startCell == null)
        {
            HidePathPreview();
            return;
        }

        List<cell> route = FindPath(startCell, hoveredCell, selectedCharacter.gameObject);
        if (route == null || (route.Count == 0 && !isMoving))
        {
            HidePathPreview();
            return;
        }

        int routeStartIndex = isMoving ? 2 : 1;
        pathPreview.positionCount = route.Count + routeStartIndex;
        if (isMoving)
        {
            pathPreview.SetPosition(0, selectedCharacter.transform.position + Vector3.up * 0.08f);
            pathPreview.SetPosition(1, GetPreviewPoint(startCell));
        }
        else
        {
            pathPreview.SetPosition(0, GetPreviewPoint(startCell));
        }

        for (int i = 0; i < route.Count; i++)
        {
            pathPreview.SetPosition(i + routeStartIndex, GetPreviewPoint(route[i]));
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

        cell startCell = gameGrid.GetCellAtPosition(startPos);
        cell targetCell = gameGrid.GetCellAtPosition(targetPos);
        if (startCell == null || targetCell == null)
        {
            return null;
        }

        return FindPath(startCell, targetCell, movingCharacter);
    }

    public cell FindNearestAdjacentCell(GameObject targetObject, CharacterScript player)
    {
        if (targetObject == null || player == null || player.CurrentCell == null)
        {
            return null;
        }

        if (gameGrid == null)
        {
            gameGrid = FindAnyObjectByType<gridManager>();
        }

        cell objectCell = gameGrid != null ? gameGrid.GetCellAtPosition(targetObject.transform.position) : null;
        cell playerCell = player.CurrentCell;
        if (objectCell == null)
        {
            return null;
        }

        cell nearestCell = null;
        float shortestPathCost = float.PositiveInfinity;
        foreach (Vector2Int offset in NeighborOffsets)
        {
            GameObject neighborObject = gameGrid.GetCell(objectCell.posX + offset.x, objectCell.posY + offset.y);
            cell neighborCell = neighborObject != null ? neighborObject.GetComponent<cell>() : null;
            List<cell> route = FindPath(playerCell, neighborCell, player.gameObject);
            if (route == null)
            {
                continue;
            }

            float pathCost = GetPathCost(playerCell, route);
            if (pathCost < shortestPathCost)
            {
                shortestPathCost = pathCost;
                nearestCell = neighborCell;
            }
        }

        return nearestCell;
    }

    private float GetPathCost(cell startCell, List<cell> route)
    {
        float cost = 0f;
        cell previousCell = startCell;
        foreach (cell routeCell in route)
        {
            bool diagonal = previousCell.posX != routeCell.posX && previousCell.posY != routeCell.posY;
            cost += diagonal ? 1.41421356f : 1f;
            previousCell = routeCell;
        }

        return cost;
    }

    public List<cell> FindPath(cell startCell, cell targetCell, GameObject movingCharacter = null)
    {
        if (gameGrid == null)
        {
            gameGrid = FindAnyObjectByType<gridManager>();
        }

        if (gameGrid == null || startCell == null || targetCell == null ||
            targetCell.isBlocked || targetCell.isBlockedByObject || targetCell.isSlowing)
        {
            return null;
        }

        if (startCell == targetCell)
        {
            return new List<cell>();
        }

        var startState = new PathState(startCell, startCell.isSlowing, Vector2Int.zero);
        var openSet = new List<PathState> { startState };
        var closedSet = new HashSet<PathState>();
        var cameFrom = new Dictionary<PathState, PathState>();
        var gScore = new Dictionary<PathState, float> { [startState] = 0f };
        var fScore = new Dictionary<PathState, float> { [startState] = Heuristic(startCell, targetCell) };

        while (openSet.Count > 0)
        {
            PathState current = openSet[0];
            for (int i = 1; i < openSet.Count; i++)
            {
                if (fScore[openSet[i]] < fScore[current])
                {
                    current = openSet[i];
                }
            }

            if (current.Tile == targetCell)
            {
                return ReconstructPath(cameFrom, startState, current);
            }

            openSet.Remove(current);
            closedSet.Add(current);

            foreach (Vector2Int offset in NeighborOffsets)
            {
                bool diagonal = offset.x != 0 && offset.y != 0;
                GameObject neighborObject = gameGrid.GetCell(current.Tile.posX + offset.x, current.Tile.posY + offset.y);
                if (neighborObject == null)
                {
                    continue;
                }

                cell neighbor = neighborObject.GetComponent<cell>();
                if (neighbor == null || !CanEnter(neighbor, movingCharacter) ||
                    (current.HasUsedHalfWall && neighbor.isSlowing) ||
                    ((current.Tile.isSlowing || neighbor.isSlowing) && diagonal) ||
                    (current.Tile.isSlowing && current.HalfWallDirection != Vector2Int.zero &&
                        offset != current.HalfWallDirection))
                {
                    continue;
                }

                Vector2Int halfWallDirection = neighbor.isSlowing ? offset : Vector2Int.zero;
                var nextState = new PathState(
                    neighbor,
                    current.HasUsedHalfWall || neighbor.isSlowing,
                    halfWallDirection);
                if (closedSet.Contains(nextState))
                {
                    continue;
                }

                if (diagonal && !CanMoveDiagonally(current.Tile, offset, movingCharacter))
                {
                    continue;
                }

                float stepCost = diagonal ? 1.41421356f : 1f;
                float tentativeGScore = gScore[current] + stepCost;
                if (gScore.TryGetValue(nextState, out float knownGScore) && tentativeGScore >= knownGScore)
                {
                    continue;
                }

                cameFrom[nextState] = current;
                gScore[nextState] = tentativeGScore;
                fScore[nextState] = tentativeGScore + Heuristic(neighbor, targetCell);
                if (!openSet.Contains(nextState))
                {
                    openSet.Add(nextState);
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

    private List<cell> ReconstructPath(
        Dictionary<PathState, PathState> cameFrom,
        PathState startState,
        PathState targetState)
    {
        var path = new List<cell>();
        PathState current = targetState;

        while (!current.Equals(startState))
        {
            path.Add(current.Tile);
            if (!cameFrom.TryGetValue(current, out PathState previous))
            {
                return null;
            }

            current = previous;
        }

        path.Reverse();
        return path;
    }

    private readonly struct PathState : System.IEquatable<PathState>
    {
        public readonly cell Tile;
        public readonly bool HasUsedHalfWall;
        public readonly Vector2Int HalfWallDirection;

        public PathState(cell tile, bool hasUsedHalfWall, Vector2Int halfWallDirection)
        {
            Tile = tile;
            HasUsedHalfWall = hasUsedHalfWall;
            HalfWallDirection = halfWallDirection;
        }

        public bool Equals(PathState other)
        {
            return Tile == other.Tile && HasUsedHalfWall == other.HasUsedHalfWall &&
                HalfWallDirection == other.HalfWallDirection;
        }

        public override bool Equals(object obj)
        {
            return obj is PathState other && Equals(other);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int tileHash = Tile != null ? Tile.GetHashCode() : 0;
                int stateHash = (tileHash * 397) ^ (HasUsedHalfWall ? 1 : 0);
                return (stateHash * 397) ^ HalfWallDirection.GetHashCode();
            }
        }
    }
}