using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Both pill bars: the friend bar (one pill per finished area) and James's bar (tick James Bar).
// Layouts: Resources/ProgressBar/ProgressBarHUD.prefab and JamesProgressBar.prefab.
public class ProgressBarHUD : MonoBehaviour
{
    [Tooltip("Ticked on JamesProgressBar.prefab: pills come from $james_results in Dialog.yarn, one W or L per minigame.")]
    public bool jamesBar;
    [Tooltip("Friend bar: the 5 pills in map order (Sandbox, Swings, Slide, Monkeybars, Roundabout)")]
    public Image[] pills;
    public Sprite winSprite;
    public Sprite loseSprite;

    // Yarn variable saying if Lola won each area
    private readonly string[] wonVariables = { "$viviana_won", "$kevin_won", "$diana_won", "$daniel_won", "$sammy_won" };

    private Canvas canvas;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateBars()
    {
        DontDestroyOnLoad(Instantiate(Resources.Load<GameObject>("ProgressBar/ProgressBarHUD")));
        DontDestroyOnLoad(Instantiate(Resources.Load<GameObject>("ProgressBar/JamesProgressBar")));
    }

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;
    }

    private void Update()
    {
        GameManager game = GameManager.Instance;
        canvas.enabled = game != null && (jamesBar ? ShowJamesBar(game) : ShowFriendBar(game));
    }

    // only in an area, once Grace gave the map
    private bool ShowFriendBar(GameManager game)
    {
        bool inArea = System.Array.IndexOf(GameManager.SceneOrder, SceneManager.GetActiveScene().name) >= 0;
        if (!inArea || !game.MapUnlocked || game.CurrentNPC != null) return false;

        for (int i = 0; i < pills.Length; i++)
            SetPill(i, game.IsAreaFinished(GameManager.SceneOrder[i]), game.YarnBool(wonVariables[i]));
        return true;
    }

    // while talking to James, from his first minigame on (hidden during comics and the sewing ending)
    private bool ShowJamesBar(GameManager game)
    {
        Yarn.Unity.DialogueRunner runner = FindAnyObjectByType<Yarn.Unity.DialogueRunner>();
        string results = null;
        if (runner != null && runner.VariableStorage != null) runner.VariableStorage.TryGetValue("$james_results", out results);
        results ??= "";

        bool withJames = SceneManager.GetActiveScene().name == "Confrontation" && game.CurrentNPC != null && game.CurrentNPC.npcName == "James";
        bool minigame = SceneManager.GetSceneByName("Minigame").isLoaded;
        bool jamesMinigame = minigame && BossDifficulty.IsBossPhase;
        if (!withJames || (results.Length == 0 && !jamesMinigame) || ComicCutscene.OnScreen || (minigame && !jamesMinigame)) return false;

        for (int i = 0; i < pills.Length; i++)
            SetPill(i, i < results.Length, i < results.Length && results[i] == 'W');
        return true;
    }

    // hides a pill, or shows it (with a pop) the first time it has a result
    // (hiding also clears pills left from an earlier playthrough)
    private void SetPill(int i, bool hasResult, bool won)
    {
        if (!hasResult) { pills[i].enabled = false; return; }
        if (pills[i].enabled) return;
        pills[i].sprite = won ? winSprite : loseSprite;
        pills[i].enabled = true;
        StartCoroutine(Pop(pills[i].transform));
        if (!jamesBar) MusicManager.PlayResult(won);   // James's pills come right after a minigame, which already chimed
    }

    // a new pill grows a bit too big, then settles
    private IEnumerator Pop(Transform pill)
    {
        for (float t = 0; t < 1; t += Time.deltaTime / 0.35f)
        {
            float size = t < 0.6f ? Mathf.Lerp(0f, 1.25f, t / 0.6f) : Mathf.Lerp(1.25f, 1f, (t - 0.6f) / 0.4f);
            pill.localScale = new Vector3(size, size, 1);
            yield return null;
        }
        pill.localScale = Vector3.one;
    }
}
