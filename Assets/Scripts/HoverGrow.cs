using UnityEngine;
using UnityEngine.EventSystems;

// Put on any UI button: it grows a little while the mouse is over it,
// squishes when you press it and bounces back when you let go.
// (QuitButton builds on this, so it does it too.)
public class HoverGrow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.15f;   // how much bigger it gets on hover
    public float pressScale = 0.8f;    // squished size while pressed
    public float bounceScale = 1.3f;   // pops this big when you let go, then settles

    private Vector3 normalScale;
    private Vector3 targetScale;

    protected void Awake()
    {
        normalScale = transform.localScale;
        targetScale = normalScale;
    }

    protected void OnDisable()
    {
        transform.localScale = normalScale;
        targetScale = normalScale;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * 15f);
    }

    public void OnPointerEnter(PointerEventData eventData) { targetScale = normalScale * hoverScale; }
    public void OnPointerExit(PointerEventData eventData) { targetScale = normalScale; }
    public void OnPointerDown(PointerEventData eventData) { transform.localScale = normalScale * pressScale; }
    public void OnPointerUp(PointerEventData eventData) { transform.localScale = normalScale * bounceScale; }
}
