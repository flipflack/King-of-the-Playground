using System.Collections;
using UnityEngine;

// Put this on the "Afterschool" text. The first time the Sandbox loads (right after the comic),
// the playground fades in blurred, the text fades in on top, then it fades to black and
// Lola says her lines (Lola Intro) in the Confrontation scene. After that it never shows again.
public class AfterschoolIntro : MonoBehaviour
{
    [SerializeField] private NPC_Data lolaTalk;              // Lola Intro (her lines after the intro)
    [SerializeField] private SpriteRenderer background;      // the Sandbox background (Main_Sandbox_BG)
    [SerializeField] private Sprite blurredBackground;       // bg_sandbox_b
    [SerializeField] private float holdTime = 1.5f;          // seconds before the fade starts
    [SerializeField] private float fadeTime = 1.5f;

    private IEnumerator Start()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.HasTalkedTo(lolaTalk))   // already seen it
        {
            gameObject.SetActive(false);
            yield break;
        }

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null) player.canMove = false;   // no walking or E bubble during the intro

        // the blurred picture, lined up exactly over the real background and drawn on top of everything
        SpriteRenderer blur = new GameObject("Afterschool Blur").AddComponent<SpriteRenderer>();
        blur.sprite = blurredBackground;
        blur.sortingOrder = 100;
        Bounds bg = background.bounds;
        Vector3 size = blurredBackground.bounds.size;
        blur.transform.localScale = new Vector3(bg.size.x / size.x, bg.size.y / size.y, 1f);
        blur.transform.position = bg.center - Vector3.Scale(blurredBackground.bounds.center, blur.transform.localScale);

        CanvasGroup text = GetComponent<CanvasGroup>();
        if (text == null) text = gameObject.AddComponent<CanvasGroup>();

        MusicManager.PlaySound("School Bell");   // the bell rings as "Afterschool" shows up

        // the screen fades in from the comic onto the blur, then the word fades in on top
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            text.alpha = t / fadeTime;
            yield return null;
        }
        text.alpha = 1f;

        yield return new WaitForSeconds(holdTime);

        // the word fades a little, then we go straight to Lola talking (the blur stays, so the NPCs never show)
        for (float t = 0; t < fadeTime / 2; t += Time.deltaTime)
        {
            text.alpha = 1f - t / fadeTime;
            yield return null;
        }

        gm.BeginConversation(lolaTalk, "Confrontation");   // fades to black from the blur
    }
}
