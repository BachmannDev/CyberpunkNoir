using UnityEngine;

[RequireComponent(typeof(Movement))]
public class EnemyScript : MonoBehaviour
{
	[SerializeField] private Vector3 enemyStartPos;
	[SerializeField] private Vector3 enemyEndPos;

	private Movement movement;
	private gridManager gameGrid;

	private void Awake()
	{
		movement = GetComponent<Movement>();
	}

    private void Start()
	{
		gameGrid = FindAnyObjectByType<gridManager>();
        if (gameGrid != null && gameGrid.size > 0)
        {
            movement.SetCurrentCell(gameGrid.GetCellAtPosition(transform.position));
        }
	}

	private void Update()
	{
        if (movement == null || movement.IsMoving || movement.CurrentCell == null ||
            gameGrid == null || gameGrid.size <= 0)
        {
            return;
        }

		cell startCell = gameGrid.GetCellAtPosition(enemyStartPos);
		cell endCell = gameGrid.GetCellAtPosition(enemyEndPos);
		if (startCell == null || endCell == null)
		{
			return;
		}

		movement.MoveTo(movement.CurrentCell == endCell ? startCell : endCell);
	}
}
