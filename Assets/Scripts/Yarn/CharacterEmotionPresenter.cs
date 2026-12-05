using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Yarn.Unity;

// Swaps Lola's and the NPC's faces using hashtags on Yarn lines:
//   Grace: sniffle #emotion:sad            -> the speaker (Grace) shows "sad"
//   Lola: What?! #emotion:upset            -> Lola shows "upset"
//   *She looks up at you* #npc:sad         -> narration: set the NPC's face
//   *You sigh* #lola:upset                 -> narration: set Lola's face
// A face stays until a later line changes it.
// Each emotion has a mouth-closed sprite and an optional mouth-open one:
// the mouth-open one is used while that character is the one talking.
public class CharacterEmotionPresenter : DialoguePresenterBase
{
    [Header("Characters on screen")]
    [SerializeField] private SpriteRenderer lolaRenderer;
    [SerializeField] private SpriteRenderer npcRenderer;
    [SerializeField] private string playerName = "Lola";

    [Header("Extra character (a 3rd person talking, e.g. Andy in Diana's fight)")]
    [Tooltip("Shows up the first time someone other than Lola or the main NPC talks, if they're in the list below.")]
    [SerializeField] private SpriteRenderer extraRenderer;
    [SerializeField] private List<NPC_Data> extraCharacters = new();

    [Header("Lola's faces")]
    [SerializeField] private Sprite lolaDefault;
    [SerializeField] private string lolaStartingEmotion = "neutral";
    [SerializeField] private List<EmotionSprite> lolaEmotions = new();

    [Header("Who is talking")]
    [Tooltip("Darken whoever is not talking, so it's clear who has the line.")]
    [SerializeField] private bool dimListener = true;
    [SerializeField] private Color listenerColor = new Color(0.65f, 0.65f, 0.65f, 1f);

    [Header("Mouth flap")]
    [Tooltip("For faces with no talking sprite of their own (e.g. Daniel angry): switch between that face and the character's normal talking sprite while the line is typing.")]
    [SerializeField] private float flapInterval = 0.12f;
    [Tooltip("Roughly how fast the dialog text types, so the mouth stops when the text does.")]
    [SerializeField] private float lettersPerSecond = 40f;
    private Coroutine flap;

    private string lolaEmotion;
    private string npcEmotion;
    private NPC_Data extraNpc;
    private string extraEmotion;
    private Vector3 extraBaseScale;
    private bool extraBaseSaved;

    public override YarnTask OnDialogueStartedAsync()
    {
        lolaEmotion = lolaStartingEmotion;
        npcEmotion = CurrentNPC() != null ? CurrentNPC().startingEmotion : null;
        if (CurrentNPC() != null && !string.IsNullOrEmpty(CurrentNPC().endingEmotion) &&
            GameManager.Instance.GetPhase(CurrentNPC()) == NPC_Data.dialogPhase.end)
            npcEmotion = CurrentNPC().endingEmotion;
        extraNpc = null;
        if (extraRenderer != null) extraRenderer.enabled = false;
        Refresh(null);
        return YarnTask.CompletedTask;
    }

    public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        StopFlap();
        string speaker = line.CharacterName;
        bool speakerIsLola = IsLola(speaker);
        bool speakerIsNpc = IsNpc(speaker);
        bool speakerIsExtra = false;
        if (!speakerIsLola && !speakerIsNpc)
        {
            NPC_Data extra = FindExtra(speaker);
            if (extra != null)
            {
                speakerIsExtra = true;
                if (extra != extraNpc) ShowExtra(extra);
            }
        }

        foreach (string tag in line.Metadata ?? Array.Empty<string>())
        {
            int colon = tag.IndexOf(':');
            if (colon <= 0) continue;
            string key = tag.Substring(0, colon).Trim().ToLowerInvariant();
            string emotion = tag.Substring(colon + 1).Trim();

            if (key == "emotion")
            {
                if (speakerIsLola) lolaEmotion = emotion;
                else if (speakerIsNpc) npcEmotion = emotion;
                else if (speakerIsExtra) extraEmotion = emotion;
            }
            else if (key == "lola") lolaEmotion = emotion;
            else if (key == "npc") npcEmotion = emotion;
        }

        Refresh(speakerIsLola ? lolaRenderer : speakerIsNpc ? npcRenderer : speakerIsExtra ? extraRenderer : null);

        string text = line.TextWithoutCharacterName.Text ?? "";
        if (speakerIsLola) StartFlap(lolaRenderer, lolaEmotions, lolaEmotion, text);
        else if (speakerIsNpc && CurrentNPC() != null) StartFlap(npcRenderer, CurrentNPC().emotionSprites, npcEmotion, text);
        else if (speakerIsExtra && extraNpc != null) StartFlap(extraRenderer, extraNpc.emotionSprites, extraEmotion, text);
        return YarnTask.CompletedTask;
    }

    // face has no talking sprite -> flap between it and the character's normal talking sprite
    private void StartFlap(SpriteRenderer r, List<EmotionSprite> list, string emotion, string text)
    {
        EmotionSprite face = EmotionSprite.Get(list, emotion);
        if (r == null || face == null || face.sprite == null || face.talkingSprite != null) return;
        Sprite talk = EmotionSprite.AnyTalking(list);
        if (talk == null) return;
        flap = StartCoroutine(Flap(r, face.sprite, talk, text.Length / Mathf.Max(1f, lettersPerSecond)));
    }

    private IEnumerator Flap(SpriteRenderer r, Sprite closed, Sprite open, float duration)
    {
        bool mouthOpen = true;
        for (float t = 0; t < duration; t += flapInterval)
        {
            r.sprite = mouthOpen ? open : closed;
            mouthOpen = !mouthOpen;
            yield return new WaitForSeconds(flapInterval);
        }
        r.sprite = closed;
        flap = null;
    }

    private void StopFlap()
    {
        if (flap != null) StopCoroutine(flap);
        flap = null;
    }

    public override YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken)
    {
        StopFlap();
        Refresh(lolaRenderer, mouthOpen: false);   // Lola is choosing what to say
        return YarnTask<DialogueOption>.FromResult(null);
    }

    public override YarnTask OnDialogueCompleteAsync()
    {
        StopFlap();
        Refresh(null);
        return YarnTask.CompletedTask;
    }

    private void Refresh(SpriteRenderer talking, bool mouthOpen = true)
    {
        if (lolaRenderer != null)
        {
            Sprite s = EmotionSprite.Find(lolaEmotions, lolaEmotion, mouthOpen && talking == lolaRenderer, lolaDefault);
            if (s != null) lolaRenderer.sprite = s;
        }

        NPC_Data npc = CurrentNPC();
        if (npcRenderer != null && npc != null)
        {
            Sprite s = npc.GetEmotionSprite(npcEmotion, mouthOpen && talking == npcRenderer);
            if (s != null) npcRenderer.sprite = s;
        }

        if (extraRenderer != null && extraNpc != null)
        {
            Sprite s = extraNpc.GetEmotionSprite(extraEmotion, mouthOpen && talking == extraRenderer);
            if (s != null) extraRenderer.sprite = s;
        }

        SpriteRenderer lit = dimListener ? talking : null;
        if (lolaRenderer != null) lolaRenderer.color = lit == null || lit == lolaRenderer ? Color.white : listenerColor;
        if (npcRenderer != null) npcRenderer.color = lit == null || lit == npcRenderer ? Color.white : listenerColor;
        if (extraRenderer != null) extraRenderer.color = lit == null || lit == extraRenderer ? Color.white : listenerColor;
    }

    private void ShowExtra(NPC_Data extra)
    {
        extraNpc = extra;
        extraEmotion = extra.startingEmotion;
        if (extraRenderer == null) return;
        if (!extraBaseSaved) { extraBaseScale = extraRenderer.transform.localScale; extraBaseSaved = true; }
        extraRenderer.transform.localScale = extraBaseScale * extra.confrontationScale;
        extraRenderer.sprite = extra.GetEmotionSprite(extraEmotion, false);
        extraRenderer.flipX = !extra.facesRight;   // stands left of the main NPC, so looks right at them
        GameManager.StandOnSameGround(extraRenderer);
        extraRenderer.transform.position += Vector3.up * extra.confrontationOffset.y;
        extraRenderer.enabled = true;
    }

    private NPC_Data FindExtra(string speaker)
    {
        if (string.IsNullOrWhiteSpace(speaker)) return null;
        foreach (NPC_Data d in extraCharacters)
            if (d != null && string.Equals(d.npcName, speaker.Trim(), StringComparison.OrdinalIgnoreCase)) return d;
        return null;
    }

    private bool IsLola(string speaker) =>
        !string.IsNullOrWhiteSpace(speaker) && string.Equals(speaker.Trim(), playerName, StringComparison.OrdinalIgnoreCase);

    private bool IsNpc(string speaker)
    {
        NPC_Data npc = CurrentNPC();
        return npc != null && !string.IsNullOrWhiteSpace(speaker) &&
               string.Equals(speaker.Trim(), npc.npcName, StringComparison.OrdinalIgnoreCase);
    }

    private static NPC_Data CurrentNPC() => GameManager.Instance != null ? GameManager.Instance.CurrentNPC : null;
}

[Serializable]
public class EmotionSprite
{
    [Tooltip("The word used in Yarn, e.g. sad -> #emotion:sad")]
    public string emotion;
    [Tooltip("Mouth closed (listening).")]
    public Sprite sprite;
    [Tooltip("Mouth open (talking). Optional: leave empty to always use the one above.")]
    public Sprite talkingSprite;

    public static EmotionSprite Get(List<EmotionSprite> list, string emotion)
    {
        if (list == null || string.IsNullOrWhiteSpace(emotion)) return null;
        foreach (EmotionSprite e in list)
            if (e != null && string.Equals(e.emotion?.Trim(), emotion.Trim(), StringComparison.OrdinalIgnoreCase)) return e;
        return null;
    }

    // the first talking sprite in the list (usually the neutral one)
    public static Sprite AnyTalking(List<EmotionSprite> list)
    {
        if (list == null) return null;
        foreach (EmotionSprite e in list)
            if (e != null && e.talkingSprite != null) return e.talkingSprite;
        return null;
    }

    public static Sprite Find(List<EmotionSprite> list, string emotion, bool talking, Sprite fallback)
    {
        if (list != null && !string.IsNullOrWhiteSpace(emotion))
        {
            foreach (EmotionSprite e in list)
            {
                if (e == null || !string.Equals(e.emotion?.Trim(), emotion.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                if (talking && e.talkingSprite != null) return e.talkingSprite;
                if (e.sprite != null) return e.sprite;
                if (e.talkingSprite != null) return e.talkingSprite;
            }
        }
        return fallback;
    }
}
