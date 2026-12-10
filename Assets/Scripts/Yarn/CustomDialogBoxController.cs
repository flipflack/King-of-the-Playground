using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn.Unity;

public class CharacterBoxThemePresenter : DialoguePresenterBase
{
    [Serializable]
    public class CharacterBoxStyle
    {
        public string characterName;      // name in the .yarn file
        public Sprite crayon;
        public Sprite boxBackground;      // optional
        public Sprite continueStar;
        public Color textColor = new Color(0.24f, 0.16f, 0.12f, 1f);
        public Color nameColor = new Color(0.15f, 0.15f, 0.15f, 1f);
    }

    [Header("UI References")]
    [SerializeField] private Image boxBackgroundImage;
    [SerializeField] private Image crayonImage;
    [SerializeField] private Image continueStarImage;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private TMP_Text characterNameText;

    [Header("Character Styles")]
    [SerializeField] private CharacterBoxStyle defaultStyle;
    [SerializeField] private List<CharacterBoxStyle> characterStyles = new();

    [Header("Narrator & Choices")]
    [Tooltip("Lines with no speaker (e.g. *Andy sits on the ground*) hide the crayon and name.")]
    [SerializeField] private bool hideCrayonForNarrator = true;
    [Tooltip("Whose crayon to show while the player is picking an option.")]
    [SerializeField] private string playerName = "Lola";

    private readonly Dictionary<string, CharacterBoxStyle> _styleLookup =
        new(StringComparer.OrdinalIgnoreCase);

    private void Awake()
    {
        _styleLookup.Clear();
        foreach (var style in characterStyles)
        {
            if (style != null && !string.IsNullOrWhiteSpace(style.characterName))
            {
                _styleLookup[style.characterName.Trim()] = style;
            }
        }
    }

    public override YarnTask OnDialogueStartedAsync()
    {
        ApplyStyle(defaultStyle);
        return YarnTask.CompletedTask;
    }

    public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
    {
        if (TryGetComponent(out CanvasGroup box)) box.alpha = 1f;   // back after <<hide_dialog_box>>
        ShowSpeaker(line.CharacterName);
        return YarnTask.CompletedTask;
    }

    public override async YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] dialogueOptions, CancellationToken cancellationToken)
    {
        // choosing what Lola says = Lola's crayon
        if (!string.IsNullOrWhiteSpace(playerName))
        {
            ShowSpeaker(playerName);
            if (characterNameText != null) characterNameText.text = playerName;
        }

        // Yarn stops this wait as soon as an option is clicked: then pop
        await YarnTask.WaitUntilCanceled(cancellationToken);
        MusicManager.PlaySound("Dialog Pop");
        return null;
    }

    public override YarnTask OnDialogueCompleteAsync()
    {
        return YarnTask.CompletedTask;
    }

    // comics use their own dialog box (ComicCutscene calls this)
    public void UseBoxBackground(Sprite box)
    {
        defaultStyle.boxBackground = box;
        boxBackgroundImage.sprite = box;
    }

    private void ShowSpeaker(string speaker)
    {
        bool isNarrator = string.IsNullOrWhiteSpace(speaker);

        if (!isNarrator && _styleLookup.TryGetValue(speaker.Trim(), out var matchedStyle))
            ApplyStyle(matchedStyle);
        else
            ApplyStyle(defaultStyle);

        bool showNameplate = !(isNarrator && hideCrayonForNarrator);
        if (crayonImage != null) crayonImage.enabled = showNameplate;
        if (characterNameText != null) characterNameText.enabled = showNameplate;
    }

    private void ApplyStyle(CharacterBoxStyle style)
    {
        if (style == null) return;

        if (boxBackgroundImage != null && style.boxBackground != null)
            boxBackgroundImage.sprite = style.boxBackground;

        if (crayonImage != null)
        {
            Sprite crayon = style.crayon != null ? style.crayon : defaultStyle?.crayon;
            if (crayon != null) crayonImage.sprite = crayon;
        }

        if (continueStarImage != null && style.continueStar != null)
            continueStarImage.sprite = style.continueStar;

        if (dialogueText != null)
            dialogueText.color = style.textColor;

        if (characterNameText != null)
            characterNameText.color = style.nameColor;
    }
}
