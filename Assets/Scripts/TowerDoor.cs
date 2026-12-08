using UnityEngine;

// Put this on the door collider object in The Tower.
// The door disappears once you've talked to the tower guards (Viviana, Daniel and Diana).
public class TowerDoor : MonoBehaviour
{
    void Start()
    {
        // $met_tower_guards is set in Dialog.yarn during the guards' talk.
        // The Tower reloads after every conversation, so checking once here is enough.
        if (GameManager.Instance != null && GameManager.Instance.YarnBool("$met_tower_guards"))
        {
            Destroy(gameObject);
        }
    }
}
