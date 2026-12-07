using UnityEngine;
using UnityEngine.SceneManagement;

// On the start menu. Each button's On Click () in the Inspector calls one of these.
public class StartScreen : MonoBehaviour
{
    [SerializeField] private string firstScene = "(Tutorial) PixieDust Sandbox";
    [SerializeField] private string introCutsceneNode = "Prologue_Cutscene";   // empty = skip the comic
    [SerializeField] private GameObject credits;
    [SerializeField] private AudioClip clickSound;

    public void StartGame()
    {
        if (introCutsceneNode == "") SceneManager.LoadScene(firstScene);
        else ComicCutscene.Play(introCutsceneNode, firstScene);
    }

    public void ToggleCredits()
    {
        credits.SetActive(!credits.activeSelf);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // Quit doesn't work in the editor
#endif
    }

    public void PlayClickSound()
    {
        // on its own object so the sound doesn't get cut off when the scene changes
        GameObject sound = new GameObject("Click Sound");
        DontDestroyOnLoad(sound);
        sound.AddComponent<AudioSource>().PlayOneShot(clickSound);
        Destroy(sound, clickSound.length);
    }
}
