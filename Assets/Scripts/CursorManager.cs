using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shows the hand cursor (and the "click" hand while the mouse is held) on the title screen,
// in Confrontation and Minigame, and everywhere once Lola has the map (<<unlock_map>>).
// Before the map, the area scenes show no cursor. The Windows cursor is always hidden
// (not locked), except in the test scenes in Assets/Scenes/Minigames/.
// While dragging a thread in the sewing minigame, the cursor is a needle instead.
// It makes itself when the game starts.
// Try sizes while playing: Hierarchy > DontDestroyOnLoad > CursorManager > "Size".
public class CursorManager : MonoBehaviour
{
    [Range(20, 200)]
    public float size = 120;   // how tall the hand is (on a 1920x1080 screen)
    [Range(20, 400)]
    public float needleSize = 180;   // how tall the sewing needle is
    [Range(-90, 90)]
    public float needleAngle = 45;   // how far the needle leans left (degrees)

    private Sprite normalHand, clickHand, needle;   // in Assets/Resources/Cursor/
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

        // a canvas on top of everything, holding one image that follows the mouse
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32767;
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        hand = new GameObject("Hand").AddComponent<Image>();
        hand.transform.SetParent(transform, false);
        hand.raycastTarget = false;   // so the hand never blocks clicks
    }

    private void Update()
    {
        bool hasMap = GameManager.Instance != null && GameManager.Instance.MapUnlocked;
        bool testScene = SceneManager.GetActiveScene().path.Contains("/Scenes/Minigames/");

        bool showHand = !testScene && (SceneManager.GetSceneByName("StartingScreen").isLoaded
                     || SceneManager.GetSceneByName("Confrontation").isLoaded
                     || SceneManager.GetSceneByName("Minigame").isLoaded
                     || hasMap);

        // dragging a thread in the sewing minigame shows the needle (in test scenes too)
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
