using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

// Comic cutscenes (like the prologue) play in the Confrontation scene with the normal dialog box.
// The comic fills the screen on a light blue background, behind the dialog box.
// Yarn: <<show_panel "cutscene_prologue1_1">> adds that panel on top, <<clear_panels>> removes them all.
// Every panel is a full 1920x1080 picture already in position, so they just stack.
//
// To play one: ComicCutscene.Play("Prologue_Cutscene", "(Tutorial) PixieDust Sandbox");
public class ComicCutscene : MonoBehaviour
{
    [SerializeField] private Color backgroundColor = new Color(0.75f, 0.88f, 1f);   // light blue
    [Tooltip("Every panel picture any comic cutscene uses (Assets/Images/comic/).")]
    [SerializeField] private Sprite[] panels;

    private static string nodeToPlay, sceneAfter;   // set by Play()
    public static bool Playing => !string.IsNullOrEmpty(nodeToPlay);   // true while the Confrontation scene loads for a comic

    private static ComicCutscene instance;
    private Canvas comic;

    public static void Play(string node, string nextScene)
    {
        nodeToPlay = node;
        sceneAfter = nextScene;
        SceneManager.LoadScene("Confrontation");
    }

    private IEnumerator Start()
    {
        instance = this;
        if (!Playing) yield break;   // normal NPC conversation, no comic

        // light blue canvas over the whole screen, just behind the dialog box (sort order 0)
        comic = new GameObject("Comic", typeof(Canvas), typeof(Image)).GetComponent<Canvas>();
        comic.renderMode = RenderMode.ScreenSpaceOverlay;
        comic.sortingOrder = -1;
        comic.GetComponent<Image>().color = backgroundColor;

        yield return null;   // wait one frame so the DialogueRunner finishes setting up
        DialogueRunner runner = FindAnyObjectByType<DialogueRunner>();
        runner.onDialogueComplete.AddListener(() => SceneManager.LoadScene(sceneAfter));
        runner.StartDialogue(nodeToPlay);
        nodeToPlay = null;
    }

    // Yarn: <<show_panel "cutscene_prologue1_0">>  (the picture's file name)
    [YarnCommand("show_panel")]
    public static void ShowPanel(string panelName)
    {
        Sprite sprite = System.Array.Find(instance.panels, p => p.name == panelName);
        if (sprite == null) { Debug.LogWarning("No comic panel called " + panelName); return; }

        Image panel = new GameObject(panelName, typeof(Image)).GetComponent<Image>();
        panel.transform.SetParent(instance.comic.transform, false);
        panel.rectTransform.anchorMin = Vector2.zero;   // stretch over the whole screen
        panel.rectTransform.anchorMax = Vector2.one;
        panel.rectTransform.sizeDelta = Vector2.zero;
        panel.sprite = sprite;
        panel.preserveAspect = true;   // keeps 16:9, blue shows on the sides of wider screens
    }

    // Yarn: <<clear_panels>>  (back to just the blue background)
    [YarnCommand("clear_panels")]
    public static void ClearPanels()
    {
        foreach (Transform panel in instance.comic.transform) Destroy(panel.gameObject);
    }
}
