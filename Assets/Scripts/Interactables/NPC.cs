using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NPC : MonoBehaviour, IInteractable
{
    public NPC_Data npcData;
    [SerializeField] private string sceneToLoad;

    private SpeechBubble bubble;
    private SpriteRenderer sr;
    private int normalOrder;
    private Transform lolaFeet;
    private SpriteRenderer lola;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        normalOrder = sr.sortingOrder;
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null)
        {
            lolaFeet = player.transform.Find("DropShadow");   // her shadow sits right at her feet
            lola = player.spriteRenderer;
        }
        UpdateOverworldLook();   // last, so an error in here can't stop the behind/in-front setup
    }

    // Lola goes behind this NPC when she stands above their line, and in front when she's below it
    private void Update()
    {
        if (npcData == null || !npcData.lolaCanGoBehind || lolaFeet == null) return;
        bool lolaIsBehind = lolaFeet.position.y > transform.position.y + npcData.behindLineY;
        sr.sortingOrder = lolaIsBehind ? lola.sortingOrder + 1 : normalOrder;
    }

    private void OnDrawGizmosSelected()
    {
        if (npcData == null || !npcData.lolaCanGoBehind) return;
        float y = transform.position.y + npcData.behindLineY;
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(new Vector3(transform.position.x - 2, y), new Vector3(transform.position.x + 2, y));
    }

    private void UpdateOverworldLook()
    {
        GameManager gm = GameManager.Instance;
        if (npcData == null || gm == null || gm.CurrentNPC != null) return;

        // Viviana, Daniel and Diana move to The Tower once you've been there (they stand guard from the start)
        bool isTowerGuard = npcData.npcName == "Viviana" || npcData.npcName == "Daniel" || npcData.npcName == "Diana";
        bool movedToTower = isTowerGuard && gm.HasVisited("The Tower") && SceneManager.GetActiveScene().name != "The Tower";

        bool condition = gm.YarnBool(npcData.afterOnlyIf);
        bool hidden = condition && npcData.hideWhenDone != null && gm.IsDoneTalking(npcData.hideWhenDone);
        if (movedToTower || hidden) { gameObject.SetActive(false); return; }

        Sprite newSprite = null;
        if (npcData.talkedSprite != null && gm.HasTalkedTo(npcData)) newSprite = npcData.talkedSprite;
        if (condition && npcData.afterSprite != null && gm.IsDoneTalking(npcData)) newSprite = npcData.afterSprite;
        if (newSprite != null)
        {
            sr.sprite = newSprite;
            sr.flipX = false;
        }
    }

    public void Interact()
    {
        GameManager gm = GameManager.Instance;
        if (npcData == null || gm == null) return;

        // bully you haven't earned yet
        if (npcData.mustTalkToFirst != null && npcData.notYetLines.Count > 0 && !gm.HasTalkedTo(npcData.mustTalkToFirst))
            ShowBubble(npcData.notYetLines);
        // heard their intro, bully not beaten yet
        else if (npcData.waitingLines.Count > 0 && gm.HasTalkedTo(npcData) && gm.GetPhase(npcData) == NPC_Data.dialogPhase.start)
            ShowBubble(npcData.waitingLines);
        // story's finished (lostLines if you lost it)
        else if (npcData.doneLines.Count > 0 && gm.IsDoneTalking(npcData))
            ShowBubble(gm.YarnBool(npcData.wonIf) || npcData.lostLines.Count == 0 ? npcData.doneLines : npcData.lostLines);
        else if (!string.IsNullOrEmpty(sceneToLoad))
            gm.BeginConversation(npcData, sceneToLoad);
        else
            Debug.LogWarning("NPC '" + name + "' needs a Scene To Load in the Inspector.");
    }

    // little speech bubble + the line's voice sound (the #tag at the end of the line)
    private void ShowBubble(List<string> lines)
    {
        if (bubble == null) bubble = GetComponent<SpeechBubble>();
        if (bubble == null) bubble = gameObject.AddComponent<SpeechBubble>();
        string sound = bubble.ShowNext(lines);
        MusicManager.PlayVoice(npcData.npcName, sound);
    }

    public void OnNotTouchingPlayer()
    {
        if (bubble != null) bubble.Hide();
    }

    public void OnTouchingPlayer() { }
}
