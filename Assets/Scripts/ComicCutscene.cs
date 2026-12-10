using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

// Comic panels on a light blue screen behind the dialog box, in the Confrontation scene.
// Yarn: <<show_panel "file name">>, <<clear_panels>>, <<hide_comic>> (also works in a normal conversation).
public class ComicCutscene : MonoBehaviour
{
    [SerializeField] private Color backgroundColor = new Color(0.75f, 0.88f, 1f);
    [SerializeField] private Sprite[] panels;
    [SerializeField] private float panelFadeTime = 0.5f;

    [Header("Comic dialog box")]
    [SerializeField] private Sprite comicDialogBox;
    [SerializeField] private float boxY = -390f;
    [SerializeField] private float moveTextDown = 118f;
    [SerializeField] private float moveCrayonDown = 130f;
    [SerializeField] private Vector2 nextButtonPosition = new Vector2(660f, -415f);

    private static string nodeToPlay, sceneAfter;
    public static bool Playing => nodeToPlay != null;

    private static ComicCutscene instance;
    private Transform comic;

    // true while comic panels are on screen (James's progress bar hides then)
    public static bool OnScreen => instance != null && instance.comic != null;

    public static void Play(string node, string nextScene)
    {
        nodeToPlay = node;
        sceneAfter = nextScene;
        SceneManager.LoadScene("Confrontation");
    }

    private IEnumerator Start()
    {
        instance = this;
        if (!Playing) yield break;   // normal conversation

        MakeComicScreen();
        UseComicDialogBox();

        yield return null;
        DialogueRunner runner = FindAnyObjectByType<DialogueRunner>();
        runner.onDialogueComplete.AddListener(() => SceneManager.LoadScene(sceneAfter));
        runner.StartDialogue(nodeToPlay);
        nodeToPlay = null;
    }

    private void MakeComicScreen()
    {
        Canvas canvas = new GameObject("Comic", typeof(Canvas), typeof(Image)).GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -1;   // behind the dialog box
        canvas.GetComponent<Image>().color = backgroundColor;
        comic = canvas.transform;
    }

    private void UseComicDialogBox()
    {
        FindAnyObjectByType<CharacterBoxThemePresenter>().UseBoxBackground(comicDialogBox);

        RectTransform box = Rect("BoxBackground");
        float height = box.sizeDelta.x * comicDialogBox.rect.height / comicDialogBox.rect.width;
        box.sizeDelta = new Vector2(box.sizeDelta.x, height);
        box.anchoredPosition = new Vector2(box.anchoredPosition.x, boxY);
        Rect("DialogText").anchoredPosition += Vector2.down * moveTextDown;
        Rect("Crayon").anchoredPosition += Vector2.down * moveCrayonDown;
        Rect("NameText").anchoredPosition += Vector2.down * moveCrayonDown;
        Rect("NextButton").anchoredPosition = nextButtonPosition;
    }

    private RectTransform Rect(string objectName)
    {
        return GameObject.Find(objectName).GetComponent<RectTransform>();
    }

    [YarnCommand("show_panel")]
    public static void ShowPanel(string panelName)
    {
        if (instance.comic == null)   // comic moment in a normal conversation
        {
            instance.MakeComicScreen();
            FadeIn(instance.comic.GetComponent<Image>());
        }

        Image panel = new GameObject(panelName, typeof(Image)).GetComponent<Image>();
        panel.transform.SetParent(instance.comic, false);
        panel.rectTransform.anchorMin = Vector2.zero;
        panel.rectTransform.anchorMax = Vector2.one;
        panel.rectTransform.sizeDelta = Vector2.zero;
        panel.sprite = System.Array.Find(instance.panels, p => p.name == panelName);
        panel.preserveAspect = true;

        FadeIn(panel);
    }

    private static void FadeIn(Graphic picture)
    {
        picture.canvasRenderer.SetAlpha(0f);
        picture.CrossFadeAlpha(1f, instance.panelFadeTime, false);
    }

    // fades the dialog box out (it comes back with the next line)
    [YarnCommand("hide_dialog_box")]
    public static IEnumerator HideDialogBox()
    {
        GameObject box = GameObject.Find("DialogBoxStyle");
        CanvasGroup group = box.GetComponent<CanvasGroup>();
        if (group == null) group = box.AddComponent<CanvasGroup>();
        float start = group.alpha;   // already hidden = stays hidden (no flash)
        for (float t = 0; t < instance.panelFadeTime; t += Time.deltaTime)
        {
            group.alpha = start * (1f - t / instance.panelFadeTime);
            yield return null;
        }
        group.alpha = 0f;
    }

    // waits for a click or Space (comics with no dialog)
    [YarnCommand("wait_for_click")]
    public static IEnumerator WaitForClick()
    {
        yield return null;   // skip the click that got us here
        // (not while the settings menu is open)
        while (Time.timeScale == 0 || (!Input.GetMouseButtonDown(0) && !Input.GetKeyDown(KeyCode.Space))) yield return null;
    }

    [YarnCommand("hide_comic")]
    public static IEnumerator HideComic()
    {
        foreach (Graphic picture in instance.comic.GetComponentsInChildren<Graphic>())
            picture.CrossFadeAlpha(0f, instance.panelFadeTime, false);
        yield return new WaitForSeconds(instance.panelFadeTime);
        Destroy(instance.comic.gameObject);
    }

    // fades the panels away but keeps the blue screen (turning a comic page)
    [YarnCommand("fade_out_panels")]
    public static IEnumerator FadeOutPanels()
    {
        foreach (Transform panel in instance.comic)
            panel.GetComponent<Graphic>().CrossFadeAlpha(0f, instance.panelFadeTime, false);
        yield return new WaitForSeconds(instance.panelFadeTime);
        ClearPanels();
    }

    [YarnCommand("clear_panels")]
    public static void ClearPanels()
    {
        foreach (Transform panel in instance.comic) Destroy(panel.gameObject);
    }
}
