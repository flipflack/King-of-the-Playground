using UnityEngine;

// Put on a sprite Lola can walk "into" (like the sandbox's front edge), with a trigger
// collider over the inside area. While Lola stands inside, this sprite draws in front of her.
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
