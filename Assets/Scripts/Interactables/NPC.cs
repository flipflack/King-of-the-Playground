using UnityEngine;
using Yarn.Unity;

public class NPC : MonoBehaviour, IInteractable
{
    public NPC_Data npcData; // attach to canvas or manager


    [SerializeField] private string sceneToLoad;
    private SpeechBubble bubble;

    public void Interact()
    {
        // bully you haven't earned yet -> brush-off bubble, go talk to the kid first
        if (npcData != null && npcData.mustTalkToFirst != null && npcData.notYetLines.Count > 0 &&
            GameManager.Instance != null && !GameManager.Instance.HasTalkedTo(npcData.mustTalkToFirst))
        {
            ShowBubble(npcData.notYetLines);
            return;
        }

        // already heard their intro, bully not beaten yet -> little bubble instead of the whole intro again
        if (npcData != null && npcData.waitingLines.Count > 0 && GameManager.Instance != null &&
            GameManager.Instance.HasTalkedTo(npcData) && GameManager.Instance.GetPhase(npcData) == NPC_Data.dialogPhase.start)
        {
            ShowBubble(npcData.waitingLines);
            return;
        }

        // story's finished -> just a little speech bubble, no conversation
        if (npcData != null && npcData.doneLines.Count > 0 &&
            GameManager.Instance != null && GameManager.Instance.IsDoneTalking(npcData))
        {
            ShowBubble(npcData.doneLines);
            return;
        }

        if (npcData != null && !string.IsNullOrEmpty(sceneToLoad))
        {
            Debug.Log($"interacted with {npcData.npcName}"); //specifies NPC to make ur life easier

            // loads scene
            GameManager.Instance.BeginConversation(npcData,sceneToLoad);
            Debug.Log("entered new scene");
        }
        else
        {
            Debug.LogWarning("enter a name in the inspector what are you doing");
        }
    }

    private void ShowBubble(System.Collections.Generic.List<string> lines)
    {
        if (bubble == null) bubble = GetComponent<SpeechBubble>();
        if (bubble == null) bubble = gameObject.AddComponent<SpeechBubble>();
        bubble.ShowNext(lines);
    }

    public void OnNotTouchingPlayer()
    {
        if (bubble != null) bubble.Hide();
    }

    public void OnTouchingPlayer()
    {
      
    }
}
