using System;
using UnityEngine;

public class EnemyObject : CellObject
{
    public int AttackPower = 3; // The attack power of the enemy
    public int MaxHealth = 3; // The maximum health of the enemy
    public float MoveSpeed = 5f;

    private int m_CurrentHealth; // The current health of the enemy
    private Animator e_animator; // Animator component for the enemy
    private bool m_IsMoving; // Flag to check if the enemy is moving
    private Vector3 m_MoveTarget; // Target position for the enemy to move to

    private void Awake()
    {
        e_animator = GetComponent<Animator>(); // Get the animator component
        GameManager.Instance.TurnManager.OnTick += TurnHappened; // Set the tile in the board manager to null
    }

    private void OnDestroy()
    {
        GameManager.Instance.TurnManager.OnTick -= TurnHappened; // Unsubscribe from the event
    }

    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
        m_CurrentHealth = MaxHealth; // Initialize the current health to the maximum health
        m_IsMoving = false; // Set the moving flag to false
    }

    public override bool PlayerWantsToEnter()
    {
        m_CurrentHealth -= 1;

        if (m_CurrentHealth > 0)
        {
            GameManager.Instance.PlayerController.Attack(); // Trigger the player attack animation
        }

        if (m_CurrentHealth <= 0)
        {
            Destroy(gameObject); // Destroy the enemy object
        }

        return false;
    }

  void Update()
  {
        if (m_IsMoving)
        {
            Vector3 currentPosition = transform.position;
            Vector3 targetPosition = m_MoveTarget;

            float step = MoveSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(currentPosition, targetPosition, step);

            if (currentPosition == targetPosition)
            {
                m_IsMoving = false;
                e_animator.SetBool("Moving", false);
            }
        }
  }

  bool MoveTo(Vector2Int coord)
    {
        var board = GameManager.Instance.BoardManager;
        m_MoveTarget = board.CellToWorld(coord); // Convert the cell coordinates to world position
        var targetCell = board.GetCellData(coord);

        if (targetCell == null || !targetCell.Passable || targetCell.ContainedObject != null)
        {
            // The target cell is not passable or already contains an object
            return false;
        }

        var currentCell = board.GetCellData(m_Cell);
        currentCell.ContainedObject = null; // Remove the enemy from the current cell

        targetCell.ContainedObject = this; // Place the enemy in the target cell
        m_Cell = coord; // Update the enemy's cell position
        m_IsMoving = true; // Set the moving flag to true
        e_animator.SetBool("Moving", true); // Set the animator to moving state

        return true; // Move was successful
    }

    void TurnHappened()
    {
        var playerCell = GameManager.Instance.PlayerController.CellPosition;

        int xDist = playerCell.x - m_Cell.x;
        int yDist = playerCell.y - m_Cell.y;

        int absXDist = Math.Abs(xDist);
        int absYDist = Math.Abs(yDist);

        if ((xDist == 0 && absYDist == 1) || (yDist == 0 && absXDist == 1))
        {
            // Player is in range, attack
            GameManager.Instance.ChangeFood(-AttackPower);
            e_animator.SetTrigger("Attack");
        }
        else
        {
            // Move towards the player
            if (absXDist > absYDist)
            {
                if (!TryMoveInX(xDist))
                {
                    // If we can't move in the x direction, try moving in the y direction
                    TryMoveInY(yDist);
                }
            }
            else
            {
                if (!TryMoveInY(yDist))
                {
                    // If we can't move in the y direction, try moving in the x direction
                    TryMoveInX(xDist);
                }
            }
        }
    }

    bool TryMoveInX(int xDist)
    {
        if (xDist > 0)
        {
            // Move towards the player in the x direction
            return MoveTo(m_Cell + Vector2Int.right);
        }

        return MoveTo(m_Cell + Vector2Int.left);
    }

    bool TryMoveInY(int yDist)
    {
        if (yDist > 0)
        {
            // Move towards the player in the y direction
            return MoveTo(m_Cell + Vector2Int.up);
        }

        return MoveTo(m_Cell + Vector2Int.down);
    }
}
