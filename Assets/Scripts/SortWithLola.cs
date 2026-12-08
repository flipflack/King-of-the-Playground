using UnityEngine;

// For props (tea set, soccer ball): Lola walks behind this while her feet are above the line, and in front when below.
// Select the object in the Scene view to see the line in yellow.
public class SortWithLola : MonoBehaviour
{
    public float behindLineY = -0.3f;   // height of the line, measured from this object's position

    private SpriteRenderer sr;
    private int normalOrder;
    private Transform lolaFeet;
    private SpriteRenderer lola;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        normalOrder = sr.sortingOrder;
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null)
        {
            lolaFeet = player.transform.Find("DropShadow");   // her shadow sits right at her feet
            lola = player.spriteRenderer;
        }
    }

    private void Update()
    {
        if (lolaFeet == null) return;
        bool lolaIsBehind = lolaFeet.position.y > transform.position.y + behindLineY;
        sr.sortingOrder = lolaIsBehind ? lola.sortingOrder + 1 : normalOrder;
    }

    private void OnDrawGizmosSelected()
    {
        float y = transform.position.y + behindLineY;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(transform.position.x - 2, y), new Vector3(transform.position.x + 2, y));
    }
}
