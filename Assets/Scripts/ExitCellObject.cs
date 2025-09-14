using UnityEngine;
using UnityEngine.Tilemaps;

public class ExitCellObject : CellObject
{
    public Tile ExitTile; // The tile that represents the exit object

    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
        GameManager.Instance.BoardManager.SetCellTile(cell, ExitTile); // Set the tile in the board manager
    }

    public override void PlayerEntered()
    {
        GameManager.Instance.NewLevel(); // Call the new level function in the game manager
    }

}
