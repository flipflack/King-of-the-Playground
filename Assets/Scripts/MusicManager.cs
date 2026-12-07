using UnityEngine;
using UnityEngine.SceneManagement;

// Plays background music and changes the song when the scene changes.
// It makes itself when the game starts, so it doesn't go in any scene.
// Songs are in Assets/Resources/Music/.
public class MusicManager : MonoBehaviour
{
    private AudioSource music;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        GameObject musicObject = new GameObject("MusicManager");
        DontDestroyOnLoad(musicObject);
        musicObject.AddComponent<MusicManager>();
    }

    private void Awake()
    {
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        music.volume = 0.7f;

        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "StartingScreen") music.Stop();
        else if (scene.name == "Confrontation") PlaySong("Regular Quest");
        else if (scene.name == "Minigame") PlaySong("Normal Minigame Music");
        else PlaySong("Walking Around the Field");
    }

    private void OnSceneUnloaded(Scene scene)
    {
        // minigame finished, back to the conversation
        if (scene.name == "Minigame") PlaySong("Regular Quest");
    }

    private void PlaySong(string songName)
    {
        AudioClip song = Resources.Load<AudioClip>("Music/" + songName);
        if (music.clip == song && music.isPlaying) return;   // already playing it

        music.clip = song;
        music.Play();
    }
}
