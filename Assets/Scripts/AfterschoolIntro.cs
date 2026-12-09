using System.Collections;
using UnityEngine;

// On the "Afterschool" text. First Sandbox visit only: blurred playground, the word fades in, then Lola talks.
public class AfterschoolIntro : MonoBehaviour
{
    [SerializeField] private NPC_Data lolaTalk;              // Lola Intro
    [SerializeField] private SpriteRenderer background;      // Main_Sandbox_BG
    [SerializeField] private Sprite blurredBackground;       // bg_sandbox_b
    [SerializeField] private float holdTime = 1.5f;
    [SerializeField] private float fadeTime = 1.5f;

    private IEnumerator Start()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.HasTalkedTo(lolaTalk))
        {
            gameObject.SetActive(false);
            yield break;
        }

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null) player.canMove = false;   // no walking or E bubble during the intro

        // the blurred picture, lined up over the real background, on top of everything
        SpriteRenderer blur = new GameObject("Afterschool Blur").AddComponent<SpriteRenderer>();
        blur.sprite = blurredBackground;
        blur.sortingOrder = 100;
        Bounds bg = background.bounds;
        Vector3 size = blurredBackground.bounds.size;
        blur.transform.localScale = new Vector3(bg.size.x / size.x, bg.size.y / size.y, 1f);
        blur.transform.position = bg.center - Vector3.Scale(blurredBackground.bounds.center, blur.transform.localScale);

        CanvasGroup text = GetComponent<CanvasGroup>();
        if (text == null) text = gameObject.AddComponent<CanvasGroup>();

        MusicManager.PlaySound("School Bell");

        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            text.alpha = t / fadeTime;
            yield return null;
        }
        text.alpha = 1f;

        yield return new WaitForSeconds(holdTime);

        // the word fades a little, then straight to Lola (the blur stays, so the NPCs never show)
        for (float t = 0; t < fadeTime / 2; t += Time.deltaTime)
        {
            text.alpha = 1f - t / fadeTime;
            yield return null;
        }

        gm.BeginConversation(lolaTalk, "Confrontation");
    }
}
