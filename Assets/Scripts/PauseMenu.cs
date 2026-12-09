using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;
    
    public GameObject pauseMenu;

    public Slider musicSlider;
    public Slider sfxSlider;

    private bool isPaused = false;
    private MusicManager musicManager;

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
        pauseMenu.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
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
