using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreen : MonoBehaviour
{
    //scene the Start button loads (must be in File > Build Profiles > Scene List)
    [SerializeField] private string firstScene = "(Tutorial) PixieDust Sandbox";

    [Tooltip("Yarn node of the comic that plays before firstScene. Leave empty to skip the comic.")]
    [SerializeField] private string introCutsceneNode = "Prologue_Cutscene";

    public void StartGame()
    {
        if (string.IsNullOrEmpty(introCutsceneNode))
            SceneManager.LoadScene(firstScene);
        else
            ComicCutscene.Play(introCutsceneNode, firstScene);
    }
}
