using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;


public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;
    public AudioMixer audioMixer;

    public Slider sfxSlider;
    public Slider musicSlider;

    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1f;

        pauseMenu.SetActive(false);

        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.75f);

        sfxSlider.value = sfxVolume;
        musicSlider.value = musicVolume;

        SetSFXVolume(sfxVolume);
        SetMusicVolume(musicVolume);

        sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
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

    public void SetSFXVolume(float volume)
    {
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20);
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    public void SetMusicVolume(float volume)
    {
        audioMixer.SetFloat("MusicVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20);
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

    }
}
