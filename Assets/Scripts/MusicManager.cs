using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Yarn.Unity;

// Plays background music and changes the song when the scene changes.
// It makes itself when the game starts, so it doesn't go in any scene.
// Songs are in Assets/Resources/Music/.
public class MusicManager : MonoBehaviour
{
    private AudioSource music;
    private AudioSource sounds;
    private AudioSource ambience;   // looping background noise, like the canteen chatter

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        DontDestroyOnLoad(new GameObject("MusicManager", typeof(MusicManager)));
    }

    private void Awake()
    {
        music = gameObject.AddComponent<AudioSource>();
        music.loop = true;
        sounds = gameObject.AddComponent<AudioSource>();
        ambience = gameObject.AddComponent<AudioSource>();
        ambience.loop = true;
        ambience.volume = 0.5f;
        music.volume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        sounds.volume = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        ambience.volume = PlayerPrefs.GetFloat("SFXVolume", 0.75f) * 0.5f;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    // stop listening when this goes away (an old one from a previous Play session can still get events)
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (ambience != null && !ComicCutscene.Playing) ambience.Stop();   // background noise ends with its scene
        if (ComicCutscene.Playing) { if (music != null) music.Stop(); }   // comics start their own music
        else if (scene.name == "StartingScreen") PlaySong("Title Music");
        else if (scene.name == "Confrontation") PlaySong(James() ? "James Encounter" : "Regular Quest");
        else if (scene.name == "Minigame") PlaySong(James() ? "James Minigame" : "Normal Minigame Music");
        else PlaySong("Walking Around the Field");
    }

    // minigame finished, back to the conversation
    private void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == "Minigame") PlaySong(James() ? "James Encounter" : "Regular Quest");
    }

    // are we talking to James? (he gets his own songs)
    private bool James()
    {
        GameManager gm = GameManager.Instance;
        return gm != null && gm.CurrentNPC != null && gm.CurrentNPC.npcName == "James";
    }

    // Yarn: <<play_music "Cutscene 1">>  (any song in Resources/Music, used by the comics)
    [YarnCommand("play_music")]
    public static void PlayMusic(string songName)
    {
        FindAnyObjectByType<MusicManager>().PlaySong(songName);
    }

    // Yarn: <<play_sound "Plushie Ripping">>  (any sound in Resources/Sounds, plays once over the music)
    [YarnCommand("play_sound")]
    public static void PlaySound(string soundName)
    {
        MusicManager manager = FindAnyObjectByType<MusicManager>();
        manager.sounds.PlayOneShot(Resources.Load<AudioClip>("Sounds/" + soundName));
    }

    // Yarn: <<play_ambience "Canteen">>  (any sound in Resources/Sounds, loops under the music until the scene changes)
    [YarnCommand("play_ambience")]
    public static void PlayAmbience(string soundName)
    {
        MusicManager manager = FindAnyObjectByType<MusicManager>();
        manager.ambience.clip = Resources.Load<AudioClip>("Sounds/" + soundName);
        manager.ambience.Play();
    }
    //Volume controls for the pause menu
    public void SetMusicVolume(float volume)
    {
        music.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        sounds.volume = volume;
        ambience.volume = volume * 0.5f;

        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    private void PlaySong(string songName)
    {
        if (music == null) return;   // AudioSource is gone (e.g. while Play mode is stopping)

        AudioClip song = Resources.Load<AudioClip>("Music/" + songName);
        if (music.clip == song && music.isPlaying) return;   // already playing it

        music.clip = song;
       
        music.Play();
    }
}
