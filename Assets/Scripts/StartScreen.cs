using UnityEngine;
using UnityEngine.SceneManagement;

// Start menu: each button's On Click () calls one of these.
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

    // Options: opens the settings menu (the same one as Esc)
    public void OpenSettings()
    {
        if (PauseMenu.Instance != null) PauseMenu.Instance.PauseGame();
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // Quit doesn't work in the editor
#endif
    }

    // the X on the credits page
    public void PlayPopSound()
    {
        MusicManager.PlaySound("Dialog Pop");
    }

    public void PlayClickSound()
    {
        // own object, so the scene change doesn't cut the sound off
        GameObject sound = new GameObject("Click Sound");
        DontDestroyOnLoad(sound);
        sound.AddComponent<AudioSource>().PlayOneShot(clickSound);
        Destroy(sound, clickSound.length);
    }
}
