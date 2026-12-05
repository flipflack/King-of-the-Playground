using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;
using System.Collections;
using System.Collections.Generic;

//singleton script, persistent
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public NPC_Data CurrentNPC { get; private set; }
    public string ReturnScene { get; private set; }

    // where Lola was standing when she started talking, so she comes back to the same spot
    private bool hasReturnPosition;
    private Vector3 returnPosition;
    private bool returnFlipX;
    private InMemoryVariableStorage variableStorage;

    // Playground areas in walking order. Walking off the left edge goes back one,
    // walking off the right edge goes forward one.
    public static readonly string[] SceneOrder =
    {
        "(Tutorial) PixieDust Sandbox",
        "Words Swings",
        "Numbers Slide",
        "Wrestling Monkeybars",
        "Plushie Roundabout",
        "The Tower",
    };
    // Who finishes each area (same order as SceneOrder): once their story is done you can
    // walk right into the next area. Walking left is always allowed.
    // Slide uses Diana and Roundabout uses Sammy, so going back to Andy / Ellie after the fight is optional.
    private static readonly string[] AreaFinishers = { "Grace", "Daisy", "Diana", "Evan", "Sammy", "" };
    private readonly HashSet<string> finishedAreas = new HashSet<string>();
    private string lastStartedNode;

    // NPCs whose story is finished: pressing E on them shows a speech bubble instead.
    private readonly HashSet<string> doneTalking = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
    // NPCs Lola has finished at least one conversation with
    private readonly HashSet<string> talkedTo = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

    // Areas Lola has walked into at least once (the map greys out the rest).
    private readonly HashSet<string> visitedAreas = new HashSet<string>();

    [Tooltip("Testing only: lets you walk into every area without finishing them.")]
    [SerializeField] private bool unlockAllAreas = false;

    private int arrivingDirection;   // +1 = walked in from the left, -1 = from the right
    private bool changingScene;

    // Grace gives Lola the map (<<unlock_map>>). Until then the MAP button is hidden.
    public bool MapUnlocked { get; private set; }

    // Each NPC's dialogue phase, kept here (not on the ScriptableObject) so it
    // survives scene changes. Unity can unload and reload a ScriptableObject
    // between scenes, and NPC_Data.OnEnable resets it back to "start" when that happens.
    private readonly Dictionary<string, NPC_Data.dialogPhase> npcPhases =
        new Dictionary<string, NPC_Data.dialogPhase>(System.StringComparer.OrdinalIgnoreCase);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);  
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        variableStorage = GetComponent<InMemoryVariableStorage>();
        SceneManager.sceneLoaded += OnSceneLoaded;

    }
    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void BeginConversation(NPC_Data npc, string sceneToLoad)
    {
        CurrentNPC = npc;
        ReturnScene = SceneManager.GetActiveScene().name;

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        hasReturnPosition = player != null;
        if (player != null)
        {
            returnPosition = player.transform.position;
            returnFlipX = player.spriteRenderer != null && player.spriteRenderer.flipX;
        }
        SceneManager.LoadScene(sceneToLoad);
    }

    public void EndConversation()
    {
        CurrentNPC = null;
        if (!string.IsNullOrEmpty(ReturnScene))
            SceneManager.LoadScene(ReturnScene);
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this) return;   // ignore events meant for an old/duplicate GameManager
        if (mode == LoadSceneMode.Additive) return;   // e.g. the Minigame scene loading on top of Confrontation

        if (System.Array.IndexOf(SceneOrder, scene.name) >= 0) visitedAreas.Add(scene.name);

        changingScene = false;
        if (arrivingDirection != 0)
        {
            PlacePlayerAtEntrance(arrivingDirection);
            arrivingDirection = 0;
            return;
        }

        if (hasReturnPosition && scene.name == ReturnScene && CurrentNPC == null)
        {
            RestorePlayerPosition();
            return;
        }
        if (CurrentNPC == null) return;   // not in a conversation (e.g. returning to the overworld)

        DialogueRunner runner = FindAnyObjectByType<DialogueRunner>();
        if (runner == null)
        {
            Debug.LogError("GameManager: no DialogueRunner found in scene '" + scene.name + "'.");
            return;
        }

        runner.VariableStorage = variableStorage;   // usepersistent storage 

        NPC npcInScene = FindAnyObjectByType<NPC>();
        if (npcInScene != null && CurrentNPC.npcSprite != null)
        {
            SpriteRenderer sr = npcInScene.GetComponent<SpriteRenderer>(); // getting the NPC sprite
            if (sr != null)
            {
                sr.sprite = CurrentNPC.npcSprite;
                sr.flipX = CurrentNPC.facesRight;   // face Lola
            }
            npcInScene.transform.position += (Vector3)CurrentNPC.confrontationOffset;
            npcInScene.transform.localScale *= CurrentNPC.confrontationScale;
            StandOnSameGround(sr);
            npcInScene.transform.position += Vector3.up * CurrentNPC.confrontationOffset.y;   // nudge up/down after lining up feet
        }

        // per-character blurred background
        DialogueBackground bg = FindAnyObjectByType<DialogueBackground>();
        if (bg == null && CurrentNPC.backgroundSprite != null)
        {
            GameObject bgObject = new GameObject("DialogueBackground");
            bgObject.AddComponent<SpriteRenderer>();
            bg = bgObject.AddComponent<DialogueBackground>();
        }
        if (bg != null) bg.SetBackground(CurrentNPC.backgroundSprite);

        StartCoroutine(StartDialogueRoutine(runner));
    }
    // moves a character up/down so their feet line up with Lola's (so heights compare properly)
    public static void StandOnSameGround(SpriteRenderer sr)
    {
        GameObject lola = GameObject.Find("Lola");
        if (sr == null || lola == null) return;
        SpriteRenderer lolaSr = lola.GetComponent<SpriteRenderer>();
        if (lolaSr == null) return;
        float dy = lolaSr.bounds.min.y - sr.bounds.min.y;
        sr.transform.position += Vector3.up * dy;
    }

    private IEnumerator StartDialogueRoutine(DialogueRunner runner)
    {
        yield return null;   // wait one frame so the DialogueRunner finishes setting itself up
        if (CurrentNPC == null || runner == null) yield break;

        runner.onDialogueComplete.AddListener(OnDialogueComplete);
        lastStartedNode = GetNodeFor(CurrentNPC);
        runner.StartDialogue(lastStartedNode);
    }
    private void OnDialogueComplete()
    {
        if (CurrentNPC != null) talkedTo.Add(CurrentNPC.npcName);

        // a conversation that ends with them in the "end" phase means their story is done
        if (CurrentNPC != null && GetPhase(CurrentNPC) == NPC_Data.dialogPhase.end)
            doneTalking.Add(CurrentNPC.npcName);

        // the area's finisher is done -> that area is done
        if (CurrentNPC != null && doneTalking.Contains(CurrentNPC.npcName))
        {
            int area = System.Array.FindIndex(AreaFinishers,
                v => string.Equals(v, CurrentNPC.npcName, System.StringComparison.OrdinalIgnoreCase));
            if (area >= 0)
            {
                finishedAreas.Add(SceneOrder[area]);
                Debug.Log("Area finished: " + SceneOrder[area]);
            }
        }
        EndConversation();
    }

    private void RestorePlayerPosition()
    {
        hasReturnPosition = false;

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;

        player.transform.position = returnPosition;
        if (player.rb != null)
        {
            player.rb.position = returnPosition;
            player.rb.linearVelocity = Vector2.zero;
        }
        if (player.spriteRenderer != null) player.spriteRenderer.flipX = returnFlipX;

        // snap the camera straight to her instead of sliding over from the spawn point
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 camPos = cam.transform.position;
            cam.transform.position = new Vector3(returnPosition.x, camPos.y, camPos.z);
        }
    }

    // Called by SceneExit. dir = +1 for the next area, -1 for the previous one.
    public void GoToNeighborScene(int dir)
    {
        if (changingScene || CurrentNPC != null) return;

        int index = System.Array.IndexOf(SceneOrder, SceneManager.GetActiveScene().name);
        int next = index + dir;
        if (index < 0 || next < 0 || next >= SceneOrder.Length) return;   // Sandbox has no left, Tower has no right
        if (dir > 0 && !IsAreaFinished(SceneOrder[index]))
        {
            Debug.Log("Can't go right yet: finish " + AreaFinishers[index] + "'s story first.");
            return;
        }

        changingScene = true;
        arrivingDirection = dir;
        hasReturnPosition = false;
        SceneManager.LoadScene(SceneOrder[next]);
    }

    // Puts Lola just inside the edge she walked in from (left edge if she was going right).
    private void PlacePlayerAtEntrance(int dir)
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;

        SceneExit.Side entranceSide = dir > 0 ? SceneExit.Side.Left : SceneExit.Side.Right;
        Collider2D edge = null;
        foreach (SceneExit exit in FindObjectsByType<SceneExit>(FindObjectsSortMode.None))
        {
            if (exit.ExitSide == entranceSide) { edge = exit.GetComponent<Collider2D>(); break; }
        }
        if (edge == null) return;

        Collider2D playerCol = player.GetComponent<Collider2D>();
        float halfWidth = playerCol != null ? playerCol.bounds.extents.x : 0.5f;
        float gap = halfWidth + 0.75f;
        float x = dir > 0 ? edge.bounds.max.x + gap : edge.bounds.min.x - gap;

        Vector3 pos = player.transform.position;
        pos.x = x;
        player.transform.position = pos;
        if (player.rb != null)
        {
            player.rb.position = pos;
            player.rb.linearVelocity = Vector2.zero;
        }
        if (player.spriteRenderer != null) player.spriteRenderer.flipX = dir < 0;

        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 camPos = cam.transform.position;
            cam.transform.position = new Vector3(x, camPos.y, camPos.z);
        }
    }

    // Map travel: only to places Lola has already been to.
    public void TravelTo(string sceneName)
    {
        if (changingScene || CurrentNPC != null) return;
        if (!IsAreaOpen(sceneName) || SceneManager.GetActiveScene().name == sceneName) return;

        changingScene = true;
        arrivingDirection = 0;
        hasReturnPosition = false;
        SceneManager.LoadScene(sceneName);
    }

    // reads a true/false yarn variable like $kevin_won (empty = true)
    public bool YarnBool(string variable)
    {
        if (string.IsNullOrEmpty(variable)) return true;
        if (!variable.StartsWith("$")) variable = "$" + variable;
        return variableStorage != null && variableStorage.TryGetValue(variable, out bool value) && value;
    }

    public bool HasTalkedTo(NPC_Data npc)
    {
        return npc != null && talkedTo.Contains(npc.npcName);
    }

    public bool IsDoneTalking(NPC_Data npc)
    {
        return npc != null && doneTalking.Contains(npc.npcName);
    }

    public bool HasVisited(string sceneName)
    {
        return visitedAreas.Contains(sceneName) || SceneManager.GetActiveScene().name == sceneName;
    }

    // an area shows on the map (and you can travel there) once the area before it is finished
    public bool IsAreaOpen(string sceneName)
    {
        int index = System.Array.IndexOf(SceneOrder, sceneName);
        if (index < 0) return false;
        if (index == 0 || HasVisited(sceneName)) return true;
        return IsAreaFinished(SceneOrder[index - 1]);
    }

    public bool IsAreaFinished(string sceneName)
    {
        return unlockAllAreas || finishedAreas.Contains(sceneName);
    }

    // Yarn: <<unlock_map>>
    [YarnCommand("unlock_map")]
    public static void UnlockMap()
    {
        if (Instance == null) return;
        Instance.MapUnlocked = true;
    }

    public NPC_Data.dialogPhase GetPhase(NPC_Data npc)
    {
        if (npc == null) return NPC_Data.dialogPhase.start;
        return npcPhases.TryGetValue(npc.npcName, out var phase) ? phase : NPC_Data.dialogPhase.start;
    }

    private string GetNodeFor(NPC_Data npc)
    {
        NPC_Data.dialogPhase phase = GetPhase(npc);
        npc.currentPhase = phase;   // keep the Inspector in sync for debugging
        return phase == NPC_Data.dialogPhase.end && !string.IsNullOrEmpty(npc.endingNode)
            ? npc.endingNode
            : npc.startingNode;
    }

    private void StorePhase(string npcName, string phase)
    {
        if (string.IsNullOrEmpty(npcName)) return;

        if (System.Enum.TryParse(phase, true, out NPC_Data.dialogPhase parsed))
        {
            npcPhases[npcName] = parsed;
            if (CurrentNPC != null && string.Equals(CurrentNPC.npcName, npcName, System.StringComparison.OrdinalIgnoreCase))
                CurrentNPC.currentPhase = parsed;
            Debug.Log($"Phase for {npcName} set to {parsed}");
        }
        else
        {
            Debug.LogWarning("Unknown phase '" + phase + "'. Use start, game or end.");
        }
    }

    // Yarn: <<set_phase "end">>  (the NPC you're talking to)
    [YarnCommand("set_phase")]
    public static void SetPhase(string phase)
    {
        if (Instance == null || Instance.CurrentNPC == null) return;
        Instance.StorePhase(Instance.CurrentNPC.npcName, phase);
    }

    // Yarn: <<set_phase_for "Grace" "end">>  (any NPC, by npcName)
    [YarnCommand("set_phase_for")]
    public static void SetPhaseFor(string npcName, string phase)
    {
        if (Instance == null) return;
        Instance.StorePhase(npcName, phase);
    }
}