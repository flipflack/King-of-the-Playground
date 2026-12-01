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

    [YarnCommand("start_minigame")]
    public IEnumerator StartMinigame(string gameName)
    {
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
            yield return manager.Play(gameName, FindAnyObjectByType<DialogueRunner>());
        }

        yield return SceneManager.UnloadSceneAsync(scene);
        SetDialogueVisible(true);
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
            foreach (string n in new[] { "Lola", "NPC", "Extra NPC" })
            {
                GameObject obj = GameObject.Find(n);
                if (obj != null && obj.GetComponent<SpriteRenderer>() != null) found.Add(obj.GetComponent<SpriteRenderer>());
            }
            hideSpritesDuringMinigame = found.ToArray();
        }

        // only bring back the ones that were showing before the minigame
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
