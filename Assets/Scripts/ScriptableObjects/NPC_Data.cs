using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New NPC Data", menuName = "NPC Data", order = 1)]
public class NPC_Data : ScriptableObject
{
    public string npcName;
    // the name(s) they talk under in Yarn if it's not npcName, comma separated (Tower guards: "Daniel", Ellie: "Ellie, Lady Sprinkles, Princess Bear")
    public string yarnName;
    // other characters standing in this conversation from the start (Diana and Viviana next to Daniel)
    public List<NPC_Data> alsoInScene = new List<NPC_Data>();
    public string startingNode;
    public string endingNode;

    public Sprite npcSprite;

    public Sprite backgroundSprite;
  
    public Vector2 confrontationOffset;

    public float confrontationScale = 1f;

    // tick if their art looks to the right (they get flipped so they face Lola)
    public bool facesRight;
    // when standing next to someone else's conversation, look at Lola instead of at the main character
    public bool extraFacesLola;

    // overworld sprite after you've talked to them once (e.g. Evan sitting up)
    public Sprite talkedSprite;
    // overworld sprite once their story is done
    public Sprite afterSprite;
    // hide them in the overworld once this character's story is done (Kevin hides when Daisy is done)
    public NPC_Data hideWhenDone;
    // only do the after sprite / hiding if this yarn variable is true, e.g. $kevin_won (empty = always)
    public string afterOnlyIf;

  
    public string startingEmotion;
    // face for their ending node (empty = use startingEmotion)
    public string endingEmotion;
    public List<EmotionSprite> emotionSprites = new List<EmotionSprite>();

    public Sprite GetEmotionSprite(string emotion, bool talking)
    {
        return EmotionSprite.Find(emotionSprites, emotion, talking, npcSprite);
    }

  
    [TextArea] public List<string> doneLines = new List<string>();

    public NPC_Data mustTalkToFirst;
  
    [TextArea] public List<string> notYetLines = new List<string>();

    // said in a bubble if you talk to them again before their bully is beaten (leave empty to replay their start node)
    [TextArea] public List<string> waitingLines = new List<string>();

    // Lola walks behind this NPC while her feet are above this line (height from the NPC's position).
    // Select the NPC in the Scene view to see it as a yellow line.
    public bool lolaCanGoBehind;
    public float behindLineY = -1.4f;

    public enum dialogPhase { start, game, end }
    public dialogPhase currentPhase;

    public string GetNodeForPhase()
    {
        return currentPhase == dialogPhase.end ? endingNode : startingNode;
    }
    public void resetData()
    {
        currentPhase = dialogPhase.start;
    }
    private void OnEnable()
    {
        resetData();
    }
}
