using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn.Unity;

// Fades picture and sound to black and back. Yarn: <<fade_out>>, <<fade_in>>.
// Fades back in by itself after a scene loads. Makes itself at game start.
public class ScreenFade : MonoBehaviour
{
    private static Image black;
    private static ScreenFade instance;
    private const float fadeTime = 0.6f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        GameObject fade = new GameObject("ScreenFade", typeof(Canvas), typeof(Image), typeof(ScreenFade));
        DontDestroyOnLoad(fade);

        Canvas canvas = fade.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        black = fade.GetComponent<Image>();
        black.color = Color.clear;
        black.raycastTarget = false;
    }

    private void Awake() { instance = this; SceneManager.sceneLoaded += OnSceneLoaded; }
    private void OnDestroy() { SceneManager.sceneLoaded -= OnSceneLoaded; }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(FadeIn());
    }

    // fades to black, then loads the scene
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
            AudioListener.volume = 1f - black.color.a;
            yield return null;
        }
    }
}
