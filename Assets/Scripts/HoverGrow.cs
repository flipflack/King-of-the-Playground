using UnityEngine;
using UnityEngine.EventSystems;

// Put on any UI button: it grows a little while the mouse is over it.
// (QuitButton builds on this, so it grows too.)
public class HoverGrow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float hoverScale = 1.15f;   // how much bigger it gets on hover

    private Vector3 normalScale;

    protected void Awake()
    {
        normalScale = transform.localScale;
    }

    protected void OnDisable()
    {
        transform.localScale = normalScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = normalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = normalScale;
    }
}
