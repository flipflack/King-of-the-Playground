using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

// Sits on the "MinigameManager" object in the Confrontation scene.
// <<start_minigame MinigameManager "marbles">> loads the Minigame scene on top of
// the conversation (same blurred background from the NPC's ScriptableObject stays
// behind it), plays the game, then unloads it and goes back to the dialog.
public class MinigameLoader : MonoBehaviour
{
    [SerializeField] private string minigameScene = "Minigame";

    //dialogue UI that gets hidden while a minigame is playing
    //(if left empty, it looks for an object named "DialogBoxStyle")
    [SerializeField] private GameObject[] hideDuringMinigame;
    //character sprites that get hidden while a minigame is playing
    //(if left empty, it looks for objects named "Lola", "NPC" and "Extra NPC")
    [SerializeField] private SpriteRenderer[] hideSpritesDuringMinigame;
    private readonly List<SpriteRenderer> wasShowing = new List<SpriteRenderer>();

    private readonly string[] bossMinigames =
    {
        "marbles",
        "countingB",
        "wordB",
        "armB",
    };
    private readonly string[] wordScrambleVersions =
    {
        "word3",
        "word4",
        "word5",
        "word6"
    };
    private int nextWordScrambleVersion = 0;

    [YarnCommand("start_minigame")]
    public IEnumerator StartMinigame(string gameName)
    {
        yield return PlayOne(gameName, false);
    }

    // <<james_minigame MinigameManager>> plays one random minigame on hard (boss) mode
    [YarnCommand("james_minigame")]
    public IEnumerator JamesMinigame()
    {
        yield return PlayOne(bossMinigames[Random.Range(0, bossMinigames.Length)], true);
    }

    private IEnumerator PlayOne(string gameName, bool hard)
    {
        BossDifficulty.IsBossPhase = hard;
        SetDialogueVisible(false);

        Scene scene = SceneManager.GetSceneByName(minigameScene);
        if (!scene.isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(minigameScene, LoadSceneMode.Additive);
            scene = SceneManager.GetSceneByName(minigameScene);
        }

        MinigameManager manager = null;
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            manager = root.GetComponentInChildren<MinigameManager>(true);
            if (manager != null) break;
        }

        if (manager == null)
        {
            Debug.LogError("No MinigameManager found in the '" + minigameScene + "' scene.");
        }
        else
        {
            string actualGameName = GetActualMinigameName(gameName);

            yield return manager.Play(actualGameName,FindAnyObjectByType<DialogueRunner>());
        }

        yield return SceneManager.UnloadSceneAsync(scene);
        BossDifficulty.IsBossPhase = false;
        SetDialogueVisible(true);
    }

    [YarnCommand("boss_phase_1")]
    public IEnumerator BossPhase1()
    {
        yield return RunBossPhase();
    }

    [YarnCommand("boss_phase_2")]
    public IEnumerator BossPhase2()
    {
        yield return RunBossPhase();
    }
    private string GetActualMinigameName(string gameName)
    {
        //Only reroute requests for the regular Word Scramble
        if (gameName.ToLower() != "wordB")
            return gameName;

        //Pick the next unused version
        string selectedVersion =
            wordScrambleVersions[nextWordScrambleVersion];

        Debug.Log("Selected Word Scramble version: " + selectedVersion);

        //Move to the next version
        nextWordScrambleVersion++;

        //After all four have been used, start over
        if (nextWordScrambleVersion >= wordScrambleVersions.Length)
        {
            nextWordScrambleVersion = 0;
        }

        return selectedVersion;
    }
    private IEnumerator RunBossPhase()
    {
        BossDifficulty.IsBossPhase = true;
        SetDialogueVisible(false);

        Scene scene = SceneManager.GetSceneByName(minigameScene);

        if (!scene.isLoaded)
        {
            yield return SceneManager.LoadSceneAsync(
                minigameScene,
                LoadSceneMode.Additive
            );

            scene = SceneManager.GetSceneByName(minigameScene);
        }

        MinigameManager manager = FindMinigameManager(scene);

        if (manager == null)
        {
            Debug.LogError("No MinigameManager found.");
        }
        else
        {
            //random 4 mgs
            for (int i = 0; i < 4; i++)
            {
                string selectedGame = bossMinigames[Random.Range(0, bossMinigames.Length)];

                Debug.Log("Boss Battle Minigame " + (i + 1) + ": " + selectedGame);

                //Wait for mg to finish before starting the next
                string actualGameName = GetActualMinigameName(selectedGame);

                yield return manager.Play(actualGameName,FindAnyObjectByType<DialogueRunner>());
            }
        }

        yield return SceneManager.UnloadSceneAsync(scene);
        BossDifficulty.IsBossPhase = false;
        SetDialogueVisible(true);
    }

    private MinigameManager FindMinigameManager(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            MinigameManager manager = root.GetComponentInChildren<MinigameManager>(true);

            if (manager != null)
                return manager;
        }

        return null;
    }


    private void SetDialogueVisible(bool visible)
    {
        if (hideDuringMinigame == null || hideDuringMinigame.Length == 0)
        {
            GameObject box = GameObject.Find("DialogBoxStyle");
            if (box != null) hideDuringMinigame = new GameObject[] { box };
        }
        if (hideSpritesDuringMinigame == null || hideSpritesDuringMinigame.Length == 0)
        {
            List<SpriteRenderer> found = new List<SpriteRenderer>();
            foreach (string n in new[] { "Lola", "NPC", "Extra NPC", "Extra NPC 2" })
            {
                GameObject obj = GameObject.Find(n);
                if (obj != null && obj.GetComponent<SpriteRenderer>() != null) found.Add(obj.GetComponent<SpriteRenderer>());
            }
            hideSpritesDuringMinigame = found.ToArray();
        }

        //only bring back the ones that were showing before the minigame
        if (!visible) wasShowing.Clear();
        foreach (SpriteRenderer sr in hideSpritesDuringMinigame)
        {
            if (sr == null) continue;
            if (!visible) { if (sr.enabled) wasShowing.Add(sr); sr.enabled = false; }
            else if (wasShowing.Contains(sr)) sr.enabled = true;
        }
        foreach (GameObject go in hideDuringMinigame)
            if (go != null) go.SetActive(visible);
    }
}
