using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Walk off the left/right edge to change areas. The map can jump back to places
// you've already been to (unexplored ones are greyed out).
// The MAP button stays hidden until Grace gives Lola the map (<<unlock_map>> in Yarn).
public class MapController : MonoBehaviour
{
    public GameObject MapCanvasMini;
    //public Canvas MapCanvasMini;
    public bool open = false;

    [Tooltip("The MAP button. If left empty, it looks for a child named \"MapToggle\".")]
    public GameObject mapToggleButton;

    [Header("Unexplored places are greyed out")]
    public Color unexploredColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private readonly System.Collections.Generic.Dictionary<TMP_Text, Color> labelColors =
        new System.Collections.Generic.Dictionary<TMP_Text, Color>();

    // map icon name (child of MapImage) -> scene it stands for
    private static readonly string[,] Places =
    {
        { "Sandbox",    "(Tutorial) PixieDust Sandbox" },
        { "Swings",     "Words Swings" },
        { "Slide",      "Numbers Slide" },
        { "Monkey Bar", "Wrestling Monkeybars" },
        { "Roundabout", "Plushie Roundabout" },
        { "The Tower",  "The Tower" },
    };

    private void Start()
    {
        if (mapToggleButton == null)
        {
            Transform t = transform.Find("MapToggle");
            if (t != null) mapToggleButton = t.gameObject;
        }
        RefreshMapButton();
    }

    public void RefreshMapButton()
    {
        bool unlocked = GameManager.Instance != null && GameManager.Instance.MapUnlocked;
        if (mapToggleButton != null) mapToggleButton.SetActive(unlocked);
        if (!unlocked && MapCanvasMini != null)
        {
            MapCanvasMini.SetActive(false);
            open = false;
        }
    }

    public void ToggleMap()
    {
        //need to stop player movement later
        open = !open;
        MapCanvasMini.SetActive(open);
        if (open) RefreshExplored();
    }

    // grey out the icons of places Lola hasn't been to yet
    public void RefreshExplored()
    {
        if (MapCanvasMini == null) return;
        for (int i = 0; i < Places.GetLength(0); i++)
        {
            Transform icon = MapCanvasMini.transform.Find(Places[i, 0]);
            if (icon == null) continue;

            bool visited = GameManager.Instance != null && GameManager.Instance.HasVisited(Places[i, 1]);
            Image img = icon.GetComponent<Image>();
            if (img != null) img.color = visited ? Color.white : unexploredColor;
            foreach (TMP_Text label in icon.GetComponentsInChildren<TMP_Text>(true))
            {
                if (!labelColors.ContainsKey(label)) labelColors[label] = label.color;
                label.color = visited ? labelColors[label] : unexploredColor;
            }
        }
    }

    // Map icons: travel back to a place you've already been. Greyed out ones do nothing.
    public void Slide() { TravelTo("Numbers Slide"); }
    public void MonkeyBar() { TravelTo("Wrestling Monkeybars"); }
    public void Swings() { TravelTo("Words Swings"); }
    public void Sandbox() { TravelTo("(Tutorial) PixieDust Sandbox"); }
    public void Roundabout() { TravelTo("Plushie Roundabout"); }
    public void Tower() { TravelTo("The Tower"); }

    private void TravelTo(string sceneName)
    {
        if (GameManager.Instance == null || !GameManager.Instance.HasVisited(sceneName)) return;
        GameManager.Instance.TravelTo(sceneName);
    }
}
