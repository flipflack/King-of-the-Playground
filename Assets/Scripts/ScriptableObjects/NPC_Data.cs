using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New NPC Data", menuName = "NPC Data", order = 1)]
public class NPC_Data : ScriptableObject
{
    public string npcName;
    // Yarn name(s) if not npcName, comma separated (e.g. "Ellie, Lady Sprinkles, Princess Bear")
    public string yarnName;
    // others standing in this conversation from the start
    public List<NPC_Data> alsoInScene = new List<NPC_Data>();
    public string startingNode;
    public string endingNode;

    public Sprite npcSprite;

    public Sprite backgroundSprite;

    public Vector2 confrontationOffset;

    public float confrontationScale = 1f;

    // tick if their art looks to the right
    public bool facesRight;
    // as an extra, look at Lola instead of the main NPC
    public bool extraFacesLola;

    // overworld sprite after you've talked to them once (e.g. Evan sitting up)
    public Sprite talkedSprite;
    public Sprite afterSprite;
    // hide them once this character's story is done (Kevin hides when Daisy is done)
    public NPC_Data hideWhenDone;
    // only swap/hide if this yarn variable is true, e.g. $kevin_won (empty = always)
    public string afterOnlyIf;

    public string startingEmotion;
    // face for their ending node (empty = use startingEmotion)
    public string endingEmotion;
    public List<EmotionSprite> emotionSprites = new List<EmotionSprite>();

    public Sprite GetEmotionSprite(string emotion, bool talking)
    {
        return EmotionSprite.Find(emotionSprites, emotion, talking, npcSprite);
    }

    // bubble lines: end a line with a voice sound, like "Go away. #hmph"
    // sounds: hm, hmph, sigh, gasp, sniffle, sniffle 2, giggle, evil giggle (no tag = silent)
    [TextArea] public List<string> doneLines = new List<string>();

    public NPC_Data mustTalkToFirst;

    [TextArea] public List<string> notYetLines = new List<string>();

    // bubble when talked to again before their bully is beaten (empty = replay the start node)
    [TextArea] public List<string> waitingLines = new List<string>();

    // bubble after their story if you LOST it: wonIf = the Yarn win variable (e.g. $sammy_won)
    public string wonIf;
    [TextArea] public List<string> lostLines = new List<string>();

    // Lola walks behind them while her feet are above this line (yellow line in the Scene view)
    public bool lolaCanGoBehind;
    public float behindLineY = -1.4f;

    public enum dialogPhase { start, game, end }
    public dialogPhase currentPhase;

    public void resetData()
    {
        currentPhase = dialogPhase.start;
    }
    private void OnEnable()
    {
        resetData();
    }
}
