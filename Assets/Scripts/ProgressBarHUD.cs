using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One win/lose pill per finished area. Layout: Resources/ProgressBar/ProgressBarHUD.prefab.
public class ProgressBarHUD : MonoBehaviour
{
    [Tooltip("The 5 pills, in map order: Sandbox, Swings, Slide, Monkeybars, Roundabout")]
    public Image[] pills;
    public Sprite winSprite;
    public Sprite loseSprite;

    // Yarn variable saying if Lola won each area
    private readonly string[] wonVariables = { "$viviana_won", "$kevin_won", "$diana_won", "$daniel_won", "$sammy_won" };

    private Canvas canvas;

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

        // only in an area, once Grace gave the map
        bool inArea = System.Array.IndexOf(GameManager.SceneOrder, SceneManager.GetActiveScene().name) >= 0;
        canvas.enabled = inArea && game.MapUnlocked && game.CurrentNPC == null;
        if (canvas.enabled) ShowFinishedAreas(game);
    }

    private void ShowFinishedAreas(GameManager game)
    {
        for (int i = 0; i < pills.Length; i++)
        {
            // (also clears pills left from an earlier playthrough)
            if (!game.IsAreaFinished(GameManager.SceneOrder[i])) { pills[i].enabled = false; continue; }
            if (pills[i].enabled) continue;

            pills[i].sprite = game.YarnBool(wonVariables[i]) ? winSprite : loseSprite;
            pills[i].enabled = true;
            StartCoroutine(Pop(pills[i].transform));
        }
    }

    // a new pill grows a bit too big, then settles
    private IEnumerator Pop(Transform pill)
    {
        float duration = 0.35f;
        for (float time = 0; time < duration; time += Time.deltaTime)
        {
            float progress = time / duration;
            float size = progress < 0.6f
                ? Mathf.Lerp(0f, 1.25f, progress / 0.6f)
                : Mathf.Lerp(1.25f, 1f, (progress - 0.6f) / 0.4f);
            pill.localScale = new Vector3(size, size, 1);
            yield return null;
        }
        pill.localScale = Vector3.one;
    }
}
