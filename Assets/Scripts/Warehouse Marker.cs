
using UnityEngine;

public class WarehouseGoal : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Win when the player reaches the warehouse.
        if (other.gameObject.name == "Player")
        {
            GameManager.Instance.WinGame();
        }
    }
}
