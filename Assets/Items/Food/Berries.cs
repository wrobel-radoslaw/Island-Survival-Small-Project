using UnityEngine;

public class Berries : MonoBehaviour
{
    public int healthIncrease = 5;

    void Update()
    {
        // Right click spożywa jagody
        if (Input.GetMouseButtonDown(1))
        {
            PlayerStats.instance.ChangeHealth(healthIncrease);
            Inventory.instance.ConsumeEquippedItem();
            Destroy(gameObject);
        }
    }
}
