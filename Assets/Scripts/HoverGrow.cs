using UnityEngine;
using UnityEngine.EventSystems;

// UI button: grows on hover, squishes on press, bounces on release.
public class HoverGrow : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    public float hoverScale = 1.15f;
    public float pressScale = 0.8f;
    public float bounceScale = 1.3f;   // size right after release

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
