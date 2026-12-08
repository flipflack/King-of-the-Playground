using UnityEngine;
using Yarn.Unity;
using UnityEngine.SceneManagement;

public class NPC : MonoBehaviour, IInteractable
{
    public NPC_Data npcData; // attach to canvas or manager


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

    // swaps to the "after" sprite, or hides them, once their story is done
    private void UpdateOverworldLook()
    {
        GameManager gm = GameManager.Instance;
        if (npcData == null || gm == null || gm.CurrentNPC != null) return;   // CurrentNPC is set while in the Confrontation scene
        // Viviana, Daniel and Diana move to The Tower once you meet them there ($met_tower_guards in Dialog.yarn)
        bool isTowerGuard = npcData.npcName == "Viviana" || npcData.npcName == "Daniel" || npcData.npcName == "Diana";
        if (isTowerGuard && gm.YarnBool("$met_tower_guards") && SceneManager.GetActiveScene().name != "The Tower")
        {
            gameObject.SetActive(false);
            return;
        }

        bool condition = gm.YarnBool(npcData.afterOnlyIf);

        if (condition && npcData.hideWhenDone != null && gm.IsDoneTalking(npcData.hideWhenDone))
        {
            gameObject.SetActive(false);
            return;
        }

        Sprite newSprite = null;
        if (npcData.talkedSprite != null && gm.HasTalkedTo(npcData)) newSprite = npcData.talkedSprite;
        if (condition && npcData.afterSprite != null && gm.IsDoneTalking(npcData)) newSprite = npcData.afterSprite;

        if (newSprite != null)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            sr.sprite = newSprite;
            sr.flipX = false;   // show it the way it is in the png
        }
    }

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
