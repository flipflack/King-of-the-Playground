using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

// James's 8-pill bar. Layout lives in Resources/ProgressBar/JamesProgressBar.prefab.
// Shows while Lola talks to James, from his first minigame on (where the instructions banner usually is).
// Pills come from $james_results in Dialog.yarn: "W" = won, "L" = lost, one letter per minigame.
public class JamesProgressBar : MonoBehaviour
{
    public Image[] pills;
    public Sprite winSprite, loseSprite;
    private Canvas canvas;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void CreateBar()
    {
        DontDestroyOnLoad(Instantiate(Resources.Load<GameObject>("ProgressBar/JamesProgressBar")));
    }

    private void Awake()
    {
        canvas = GetComponent<Canvas>();
        canvas.enabled = false;
    }

    private void Update()
    {
        string results = "";
        DialogueRunner runner = FindAnyObjectByType<DialogueRunner>();
        if (runner != null && runner.VariableStorage != null) runner.VariableStorage.TryGetValue("$james_results", out results);
        results ??= "";

        NPC_Data npc = GameManager.Instance != null ? GameManager.Instance.CurrentNPC : null;
        bool withJames = SceneManager.GetActiveScene().name == "Confrontation" && npc != null && npc.npcName == "James";
        bool minigame = SceneManager.GetSceneByName("Minigame").isLoaded;
        bool jamesMinigame = minigame && BossDifficulty.IsBossPhase;   // the sewing ending keeps its own instructions

        canvas.enabled = withJames && (results.Length > 0 || jamesMinigame) && !ComicCutscene.OnScreen && (!minigame || jamesMinigame);
        if (!canvas.enabled) return;

        for (int i = 0; i < pills.Length; i++)
        {
            if (i >= results.Length) { pills[i].enabled = false; continue; }   // no result yet
            if (pills[i].enabled) continue;                                     // already shown
            pills[i].sprite = results[i] == 'W' ? winSprite : loseSprite;
            pills[i].enabled = true;
            StartCoroutine(Pop(pills[i].transform));
        }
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
