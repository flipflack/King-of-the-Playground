using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Hand cursor everywhere (needle while sewing). Makes itself at game start; Windows cursor only in test scenes.
// Try sizes while playing: Hierarchy > DontDestroyOnLoad > CursorManager.
public class CursorManager : MonoBehaviour
{
    [Range(20, 200)]
    public float size = 120;   // how tall the hand is (on a 1920x1080 screen)
    [Range(20, 400)]
    public float needleSize = 180;   // how tall the sewing needle is
    [Range(-90, 90)]
    public float needleAngle = 45;   // how far the needle leans left (degrees)

    private Sprite normalHand, clickHand, needle;
    private Image hand;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        DontDestroyOnLoad(new GameObject("CursorManager", typeof(CursorManager)));
    }

    private void Awake()
    {
        normalHand = Resources.Load<Sprite>("Cursor/Hand Cursor");
        clickHand = Resources.Load<Sprite>("Cursor/Hand Cursor Click");
        needle = Resources.Load<Sprite>("Cursor/Needle");

        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        hand = new GameObject("Hand").AddComponent<Image>();
        hand.transform.SetParent(transform, false);
        hand.raycastTarget = false;
    }

    private void Update()
    {
        bool testScene = SceneManager.GetActiveScene().path.Contains("/Scenes/Minigames/");
        bool showHand = !testScene;

        // the needle shows in test scenes too
        SewingMinigame sewing = FindAnyObjectByType<SewingMinigame>();
        bool sewingNow = sewing != null && sewing.IsSewing;

        hand.enabled = showHand || sewingNow;
        Cursor.visible = testScene && !sewingNow;
        if (!hand.enabled) return;

        hand.transform.position = Input.mousePosition;

        if (sewingNow)
        {
            // the needle's tip is the click point
            hand.sprite = needle;
            hand.rectTransform.pivot = new Vector2(0.75f, 0f);
            hand.rectTransform.sizeDelta = new Vector2(needleSize * needle.rect.width / needle.rect.height, needleSize);
            hand.transform.localEulerAngles = new Vector3(0, 0, needleAngle);   // tilts around the tip
            return;
        }

        // the pivot is the fingertip (0,0 = bottom-left of the picture, 1,1 = top-right)
        bool clicking = Input.GetMouseButton(0);
        hand.sprite = clicking ? clickHand : normalHand;
        hand.rectTransform.pivot = clicking ? new Vector2(0.15f, 0.97f) : new Vector2(0.22f, 0.99f);
        hand.rectTransform.sizeDelta = new Vector2(size, size);
        hand.transform.localEulerAngles = Vector3.zero;
    }
}
