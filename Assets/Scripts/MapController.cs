using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

// The map: travel to any unlocked place (locked ones greyed out). Hidden until <<unlock_map>>.
public class MapController : MonoBehaviour
{
    public GameObject MapCanvasMini;
    public bool open = false;
    public AudioClip openMapSound;   // Assets/Foley/Opening Map.mp3

    [Tooltip("The MAP button. If left empty, it looks for a child named \"MapToggle\".")]
    public GameObject mapToggleButton;

    [Header("Unexplored places are greyed out")]
    public Color unexploredColor = new Color(0.35f, 0.35f, 0.35f, 1f);

    private readonly Dictionary<TMP_Text, Color> labelColors = new Dictionary<TMP_Text, Color>();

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
        if (Time.timeScale == 0) return;   // no map while the game is paused (one menu at a time)
        open = !open;
        MapCanvasMini.SetActive(open);

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null) player.canMove = !open;
        if (open) RefreshExplored();
        if (open && openMapSound != null) AudioSource.PlayClipAtPoint(openMapSound, Camera.main.transform.position);
    }

    // the X on the map
    public void CloseMap()
    {
        MusicManager.PlaySound("Dialog Pop");
        ToggleMap();
    }

    // the gear button next to MAP
    public void OpenPauseMenu()
    {
        if (PauseMenu.Instance != null && Time.timeScale > 0) PauseMenu.Instance.PauseGame();
    }

    public void RefreshExplored()
    {
        if (MapCanvasMini == null) return;
        for (int i = 0; i < Places.GetLength(0); i++)
        {
            Transform icon = MapCanvasMini.transform.Find(Places[i, 0]);
            if (icon == null) continue;

            bool visited = GameManager.Instance != null && GameManager.Instance.IsAreaOpen(Places[i, 1]);
            Image img = icon.GetComponent<Image>();
            if (img != null) img.color = visited ? Color.white : unexploredColor;
            foreach (TMP_Text label in icon.GetComponentsInChildren<TMP_Text>(true))
            {
                if (!labelColors.ContainsKey(label)) labelColors[label] = label.color;
                label.color = visited ? labelColors[label] : unexploredColor;
            }
        }
    }

    // Map icon buttons
    public void Slide() { TravelTo("Numbers Slide"); }
    public void MonkeyBar() { TravelTo("Wrestling Monkeybars"); }
    public void Swings() { TravelTo("Words Swings"); }
    public void Sandbox() { TravelTo("(Tutorial) PixieDust Sandbox"); }
    public void Roundabout() { TravelTo("Plushie Roundabout"); }
    public void Tower() { TravelTo("The Tower"); }

    private void TravelTo(string sceneName)
    {
        if (GameManager.Instance != null) GameManager.Instance.TravelTo(sceneName);
    }
}
