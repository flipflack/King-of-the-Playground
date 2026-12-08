using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

// Fades the screen and the sound to black and back (fadeTime seconds each way).
// Yarn: <<fade_out>> and <<fade_in>>. When a new scene loads, it fades back in by itself.
// It makes itself when the game starts, so it doesn't go in any scene.
public class ScreenFade : MonoBehaviour
{
    private static Image black;
    private static ScreenFade instance;
    private const float fadeTime = 0.6f;   // seconds, same for fading out and in

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        GameObject fade = new GameObject("ScreenFade", typeof(Canvas), typeof(Image), typeof(ScreenFade));
        DontDestroyOnLoad(fade);

        Canvas canvas = fade.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;   // on top of everything

        black = fade.GetComponent<Image>();   // fills the whole screen
        black.color = Color.clear;            // see-through to start with
        black.raycastTarget = false;
    }

    private void Awake() { instance = this; SceneManager.sceneLoaded += OnSceneLoaded; }
    private void OnDestroy() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(FadeIn());
    }

    // fades to black, then loads the scene (it fades back in by itself)
    public static void LoadScene(string sceneName)
    {
        instance.StopAllCoroutines();   // a fade-in still running would fight the fade-out forever
        instance.StartCoroutine(FadeOutThenLoad(sceneName));
    }

    private static IEnumerator FadeOutThenLoad(string sceneName)
    {
        yield return FadeOut();
        SceneManager.LoadScene(sceneName);
    }

    [YarnCommand("fade_out")]
    public static IEnumerator FadeOut() { return FadeTo(1f); }

    [YarnCommand("fade_in")]
    public static IEnumerator FadeIn() { return FadeTo(0f); }

    private static IEnumerator FadeTo(float darkness)
    {
        while (black.color.a != darkness)
        {
            // capped so the long frame while a scene loads doesn't skip most of the fade
            float step = Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime;
            black.color = new Color(0f, 0f, 0f, Mathf.MoveTowards(black.color.a, darkness, step));
            AudioListener.volume = 1f - black.color.a;   // sound fades with the picture
            yield return null;
        }
    }
}
