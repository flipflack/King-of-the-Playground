using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Pill bar at the top of the screen: one pill per finished area (win or lose picture).
// It makes itself from Assets/Resources/ProgressBar/ProgressBarHUD.prefab (edit the layout there).
public class ProgressBarHUD : MonoBehaviour
{
    [Tooltip("The 5 pills, in map order: Sandbox, Swings, Slide, Monkeybars, Roundabout")]
    public Image[] pills;
    public Sprite winSprite;
    public Sprite loseSprite;

    // The Yarn variable (set in Dialog.yarn) that says if Lola won each area.
    private readonly string[] wonVariables = { "$viviana_won", "$kevin_won", "$diana_won", "$daniel_won", "$sammy_won" };

    private Canvas canvas;

    // Runs once when the game starts: puts the bar in the game and keeps it between scenes.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateBar()
    {
        GameObject prefab = Resources.Load<GameObject>("ProgressBar/ProgressBarHUD");
        DontDestroyOnLoad(Instantiate(prefab));
    }

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;
    }

    private void Update()
    {
        GameManager game = GameManager.Instance;
        if (game == null) return;

        // Only show the bar after Grace gives the map while walking around an area.
        bool inArea = System.Array.IndexOf(GameManager.SceneOrder, SceneManager.GetActiveScene().name) >= 0;
        canvas.enabled = inArea && game.MapUnlocked && game.CurrentNPC == null;
        if (canvas.enabled) ShowFinishedAreas(game);
    }

    // Turns on the pill of every area that is finished but has no pill yet.
    private void ShowFinishedAreas(GameManager game)
    {
        for (int i = 0; i < pills.Length; i++)
        {
            if (pills[i].enabled || !game.IsAreaFinished(GameManager.SceneOrder[i])) continue;

            pills[i].sprite = game.YarnBool(wonVariables[i]) ? winSprite : loseSprite;
            pills[i].enabled = true;
            StartCoroutine(Pop(pills[i].transform));
        }
    }

    // Makes a new pill grow a little too big and then settle, so you notice it.
    private IEnumerator Pop(Transform pill)
    {
        float duration = 0.35f;
        for (float time = 0; time < duration; time += Time.deltaTime)
        {
            float progress = time / duration;
            float size = progress < 0.6f
                ? Mathf.Lerp(0f, 1.25f, progress / 0.6f)          // grow
                : Mathf.Lerp(1.25f, 1f, (progress - 0.6f) / 0.4f); // settle
            pill.localScale = new Vector3(size, size, 1);
            yield return null;
        }
        pill.localScale = Vector3.one;
    }
}
