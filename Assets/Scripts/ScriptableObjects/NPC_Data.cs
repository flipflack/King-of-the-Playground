using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New NPC Data", menuName = "NPC Data", order = 1)]
public class NPC_Data : ScriptableObject
{
    public string npcName;
    public string startingNode;
    public string endingNode;

    public Sprite npcSprite;

    public Sprite backgroundSprite;
  
    public Vector2 confrontationOffset;

    public float confrontationScale = 1f;

  
    public string startingEmotion;
    public List<EmotionSprite> emotionSprites = new List<EmotionSprite>();

    public Sprite GetEmotionSprite(string emotion, bool talking)
    {
        return EmotionSprite.Find(emotionSprites, emotion, talking, npcSprite);
    }

  
    [TextArea] public List<string> doneLines = new List<string>();

    public NPC_Data mustTalkToFirst;
  
    [TextArea] public List<string> notYetLines = new List<string>();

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
