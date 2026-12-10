using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

// Picks the music for each scene. Makes itself at game start. Songs: Resources/Music, sounds: Resources/Sounds.
public class MusicManager : MonoBehaviour
{
    private AudioSource music;
    private AudioSource sounds;
    private AudioSource ambience;
    private float jamesMinigameTime;   // James's minigame song goes on where it stopped (his minigames come one after another)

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
        music.volume = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        sounds.volume = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        ambience.volume = PlayerPrefs.GetFloat("SFXVolume", 0.75f) * 0.5f;
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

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

    private void OnSceneUnloaded(Scene scene)
    {
        if (scene.name == "Minigame") PlaySong(James() ? "James Encounter" : "Regular Quest");
    }

    // James gets his own songs
    private bool James()
    {
        GameManager gm = GameManager.Instance;
        return gm != null && gm.CurrentNPC != null && gm.CurrentNPC.npcName == "James";
    }

    // Yarn: <<play_music "Cutscene 1">>
    [YarnCommand("play_music")]
    public static void PlayMusic(string songName)
    {
        FindAnyObjectByType<MusicManager>().PlaySong(songName);
    }

    // Yarn: <<play_sound "Plushie Ripping">>
    [YarnCommand("play_sound")]
    public static void PlaySound(string soundName)
    {
        FindAnyObjectByType<MusicManager>().sounds.PlayOneShot(Resources.Load<AudioClip>("Sounds/" + soundName));
    }

    // music box chime for a win or a loss (after each minigame, and on the top progress bar)
    public static void PlayResult(bool won)
    {
        PlaySound(won ? "Chime Win" : "Chime Lose");
    }

    // little kid voice sounds (Resources/Sounds/Voices): boys get the lower-pitched copies
    private static readonly string[] Boys = { "Kevin", "Andy", "Evan", "Daniel", "James", "Tower Guards" };

    public static void PlayVoice(string character, string sound)
    {
        if (string.IsNullOrEmpty(sound) || string.IsNullOrEmpty(character)) return;
        bool boy = System.Array.Exists(Boys, b => string.Equals(b, character.Trim(), System.StringComparison.OrdinalIgnoreCase));
        PlaySound("Voices/" + (boy ? "Boy " : "Girl ") + sound);
    }

    // Yarn: <<play_ambience "Canteen">>  (loops until the scene changes)
    [YarnCommand("play_ambience")]
    public static void PlayAmbience(string soundName)
    {
        MusicManager manager = FindAnyObjectByType<MusicManager>();
        manager.ambience.clip = Resources.Load<AudioClip>("Sounds/" + soundName);
        manager.ambience.Play();
    }

    public void SetMusicVolume(float volume)
    {
        PlayerPrefs.SetFloat("MusicVolume", volume);
        if (music.clip != null) music.volume = volume * Mix(music.clip.name);
    }

    public void SetSFXVolume(float volume)
    {
        sounds.volume = volume;
        ambience.volume = volume * 0.5f;
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    private void PlaySong(string songName)
    {
        if (music == null) return;   // gone while Play mode stops

        AudioClip song = Resources.Load<AudioClip>("Music/" + songName);
        if (music.clip == song && music.isPlaying) return;

        if (music.clip != null && music.clip.name == "James Minigame") jamesMinigameTime = music.time;

        music.clip = song;
        music.volume = PlayerPrefs.GetFloat("MusicVolume", 0.7f) * Mix(songName);
        music.Play();
        if (songName == "James Minigame") music.time = jamesMinigameTime;
    }

    // songs mixed louder play quieter (1 = the slider's volume)
    private float Mix(string songName)
    {
        if (songName == "Title Music") return 0.2f;
        if (songName.StartsWith("James") || songName.StartsWith("Cutscene")) return 0.5f;
        return 1f;
    }
}
