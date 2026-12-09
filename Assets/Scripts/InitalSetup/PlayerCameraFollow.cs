using UnityEngine;

// Follows Lola sideways, but never shows past the left or right edge of the background.
public class PlayerCameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float dampTime = 0f;
    [SerializeField] private Vector3 followOffset = Vector3.zero;

    [Tooltip("The camera stays inside this sprite. Leave empty to use Manual Min X / Max X.")]
    [SerializeField] private SpriteRenderer background;
    [SerializeField] private float manualMinX = -10f;
    [SerializeField] private float manualMaxX = 10f;

    // The Tower only: also follow up and down, inside the background
    [SerializeField] private bool followY = false;

    private Camera cam;
    private Vector3 velocity;
    private float fixedY;
    private Bounds bounds;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void Start()
    {
        fixedY = transform.position.y;
        if (background != null) bounds = background.bounds;
        else bounds.SetMinMax(new Vector3(manualMinX, 0, 0), new Vector3(manualMaxX, 0, 0));
    }

    private void LateUpdate()
    {
        if (!target) return;

        Vector3 dest = target.position + followOffset + new Vector3(0, 0, -10f);
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        dest.y = followY && background != null
            ? Mathf.Clamp(dest.y, bounds.min.y + halfHeight, bounds.max.y - halfHeight)
            : fixedY;

        float minX = bounds.min.x + halfWidth;
        float maxX = bounds.max.x - halfWidth;
        dest.x = minX <= maxX ? Mathf.Clamp(dest.x, minX, maxX) : bounds.center.x;   // narrow background = stay centered

        transform.position = Vector3.SmoothDamp(transform.position, dest, ref velocity, dampTime);
    }
}
