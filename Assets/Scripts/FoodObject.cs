using UnityEngine;

public class FoodObject : CellObject
{
    public int FoodPoints;
    public override void PlayerEntered()
    {
        Destroy(gameObject);

        GameManager.Instance.ChangeFood(FoodPoints);
    }

}
