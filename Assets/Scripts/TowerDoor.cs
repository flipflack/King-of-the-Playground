using UnityEngine;

// The Tower's door collider: gone once you've talked to the tower guards.
public class TowerDoor : MonoBehaviour
{
    void Start()
    {
        // The Tower reloads after every conversation, so checking once is enough
        if (GameManager.Instance != null && GameManager.Instance.YarnBool("$met_tower_guards"))
        {
            Destroy(gameObject);
        }
    }
}
