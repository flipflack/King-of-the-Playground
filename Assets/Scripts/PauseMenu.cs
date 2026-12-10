using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;
    
    public GameObject pauseMenu;
    public GameObject closeGear;   // gear drawn on top of the menu: click it again to close

    public Slider musicSlider;
    public Slider sfxSlider;

    private bool isPaused = false;
    private MusicManager musicManager;

    // makes the pause menu (Resources/UI/PauseMenu prefab) in whatever scene the game starts in
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        if (Instance == null) Instantiate(Resources.Load<GameObject>("UI/PauseMenu"));
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {
        musicManager = FindAnyObjectByType<MusicManager>();

        Time.timeScale = 1f;
        pauseMenu.SetActive(false);

        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.7f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        musicManager.SetMusicVolume(musicSlider.value);
        musicManager.SetSFXVolume(sfxSlider.value);

        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        // one menu at a time: close the map first
        MapController map = FindAnyObjectByType<MapController>();
        if (map != null && map.open) map.ToggleMap();

        pauseMenu.SetActive(true);
        closeGear.SetActive(FindAnyObjectByType<MapController>() != null);   // only where the gear button is (area scenes)
        Time.timeScale = 0f;
        isPaused = true;
        SetDialogueKeys(false);
    }

    // the X on the settings menu
    public void CloseMenu()
    {
        MusicManager.PlaySound("Dialog Pop");
        ResumeGame();
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
        SetDialogueKeys(true);
    }

    // Space doesn't move the dialogue on while paused
    private void SetDialogueKeys(bool on)
    {
        foreach (var keys in FindObjectsByType<Yarn.Unity.LineAdvancerInput.KeyCodes>(FindObjectsSortMode.None))
            keys.enabled = on;
    }

    public void SetMusicVolume(float volume)
    {
        musicManager.SetMusicVolume(volume);
    }

    public void SetSFXVolume(float volume)
    {
        musicManager.SetSFXVolume(volume);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif

    }
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
