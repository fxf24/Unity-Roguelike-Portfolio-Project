using UnityEngine;
using UnityEngine.Tilemaps;

public class WallObject : CellObject
{
    public Tile ObsticleTile; // The tile that represents the wall object
    public Tile DamagedTile;
    public int MaxHealth = 3; // The maximum health of the wall

    private int m_CurrentHealth; // The current health of the wall
    private Tile m_OriginalTile;
    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
        m_CurrentHealth = MaxHealth; // Initialize the current health to the maximum health

        m_OriginalTile = GameManager.Instance.BoardManager.GetCellTile(cell); // Get the original tile from the board manager

        GameManager.Instance.BoardManager.SetCellTile(cell, ObsticleTile); // Set the tile in the board manager
    }

    public override bool PlayerWantsToEnter()
    {
        m_CurrentHealth -= 1; // Decrease the health of the wall


        if (m_CurrentHealth == 1)
        {
            GameManager.Instance.BoardManager.SetCellTile(m_Cell, DamagedTile); // Change the tile to the damaged tile
        }
        if (m_CurrentHealth > 0)
        {
            GameManager.Instance.PlayerController.Attack(); // Trigger the player attack animation
            return false;
        }

        GameManager.Instance.BoardManager.SetCellTile(m_Cell, m_OriginalTile); 
        Destroy(gameObject); 
        return true; 
    }

}
