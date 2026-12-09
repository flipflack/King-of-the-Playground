using UnityEngine;

// Sprite Lola walks "into" (trigger over the inside): drawn in front of her while she's inside.
public class CoverWhenInside : MonoBehaviour
{
    public int insideOrder = 60;    // in front of Lola (she's 55)
    public int outsideOrder = 40;   // behind Lola

    private SpriteRenderer sprite;

    private void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        sprite.sortingOrder = outsideOrder;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) sprite.sortingOrder = insideOrder;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerMovement>() != null) sprite.sortingOrder = outsideOrder;
    }
}
