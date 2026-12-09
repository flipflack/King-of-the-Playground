using UnityEngine;

// On the left/right edge colliders: walking into one loads the previous/next area.
public class SceneExit : MonoBehaviour
{
    public enum Side { Left, Right }

    [SerializeField] private Side side;
    public Side ExitSide => side;

    private void OnCollisionEnter2D(Collision2D collision) { TryExit(collision.collider); }
    private void OnTriggerEnter2D(Collider2D other) { TryExit(other); }

    private void TryExit(Collider2D other)
    {
        if (other == null || other.GetComponentInParent<PlayerMovement>() == null) return;
        if (GameManager.Instance == null) return;

        GameManager.Instance.GoToNeighborScene(side == Side.Right ? 1 : -1);
    }
}
