using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;
using System.Collections;
using System.Collections.Generic;

// Keeps the game's progress between scenes (only one exists). Starts each NPC conversation.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public NPC_Data CurrentNPC { get; private set; }
    public string ReturnScene { get; private set; }
    public bool MapUnlocked { get; private set; }

    // Playground areas in walking order
    public static readonly string[] SceneOrder =
    {
        "(Tutorial) PixieDust Sandbox", "Words Swings", "Numbers Slide",
        "Wrestling Monkeybars", "Plushie Roundabout", "The Tower",
    };
    // whose finished story opens the next area (same order)
    private static readonly string[] AreaFinishers = { "Grace", "Daisy", "Diana", "Evan", "Sammy", "" };

    [Tooltip("Testing only: lets you walk into every area without finishing them.")]
    [SerializeField] private bool unlockAllAreas = false;
    [Tooltip("Testing only: shows the MAP button right away, without Grace giving you the map.")]
    [SerializeField] private bool showMap = false;

    private static readonly System.StringComparer IgnoreCase = System.StringComparer.OrdinalIgnoreCase;
    private readonly HashSet<string> finishedAreas = new HashSet<string>();
    private readonly HashSet<string> visitedAreas = new HashSet<string>();
    private readonly HashSet<string> talkedTo = new HashSet<string>(IgnoreCase);
    private readonly HashSet<string> doneTalking = new HashSet<string>(IgnoreCase);  // story done = speech bubble only
    // each NPC's phase lives here, because Unity can reset the ScriptableObject between scenes
    private readonly Dictionary<string, NPC_Data.dialogPhase> npcPhases = new Dictionary<string, NPC_Data.dialogPhase>(IgnoreCase);

    private InMemoryVariableStorage variableStorage;
    private int arrivingDirection;   // +1 = walked in from the left, -1 = from the right
    private bool changingScene;

    // where Lola stood when she started talking, so she comes back to the same spot
    private bool hasReturnPosition;
    private Vector3 returnPosition;
    private bool returnFlipX;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        variableStorage = GetComponent<InMemoryVariableStorage>();
        if (variableStorage == null) variableStorage = gameObject.AddComponent<InMemoryVariableStorage>();
        if (showMap) MapUnlocked = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this) SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void BeginConversation(NPC_Data npc, string sceneToLoad)
    {
        if (changingScene) return;
        CurrentNPC = npc;
        ReturnScene = SceneManager.GetActiveScene().name;

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        hasReturnPosition = player != null;
        if (player != null)
        {
            returnPosition = player.transform.position;
            returnFlipX = player.spriteRenderer != null && player.spriteRenderer.flipX;
        }
        ScreenFade.LoadScene(sceneToLoad);
    }

    public void EndConversation()
    {
        CurrentNPC = null;
        if (!string.IsNullOrEmpty(ReturnScene)) ScreenFade.LoadScene(ReturnScene);
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this || mode == LoadSceneMode.Additive) return;

        // back on the start menu = the playthrough is over
        if (scene.name == "StartingScreen") { Destroy(gameObject); return; }

        if (System.Array.IndexOf(SceneOrder, scene.name) >= 0) visitedAreas.Add(scene.name);
        changingScene = false;

        if (arrivingDirection != 0)
        {
            PlacePlayerAtEntrance(arrivingDirection);
            arrivingDirection = 0;
        }
        else if (CurrentNPC == null)
        {
            if (hasReturnPosition && scene.name == ReturnScene) RestorePlayerPosition();
        }
        else SetUpConversation(scene);
    }

    private void SetUpConversation(Scene scene)
    {
        DialogueRunner runner = FindAnyObjectByType<DialogueRunner>();
        if (runner == null) { Debug.LogError("GameManager: no DialogueRunner in scene '" + scene.name + "'."); return; }
        runner.VariableStorage = variableStorage;

        NPC npcInScene = FindAnyObjectByType<NPC>();
        if (npcInScene != null)
        {
            SpriteRenderer sr = npcInScene.GetComponent<SpriteRenderer>();
            sr.enabled = CurrentNPC.npcSprite != null;   // no sprite = Lola talking on her own (Lola Intro)
            if (sr.enabled)
            {
                sr.sprite = CurrentNPC.npcSprite;
                sr.flipX = CurrentNPC.facesRight;
                npcInScene.transform.localScale *= CurrentNPC.confrontationScale;
                StandOnSameGround(sr);
                npcInScene.transform.position += (Vector3)CurrentNPC.confrontationOffset;
            }
        }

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
        SpriteRenderer lolaSr = lola != null ? lola.GetComponent<SpriteRenderer>() : null;
        if (sr == null || lolaSr == null) return;
        sr.transform.position += Vector3.up * (lolaSr.bounds.min.y - sr.bounds.min.y);
    }

    private IEnumerator StartDialogueRoutine(DialogueRunner runner)
    {
        yield return null;   // wait one frame so the DialogueRunner finishes setting itself up
        if (CurrentNPC == null || runner == null) yield break;
        runner.onDialogueComplete.AddListener(OnDialogueComplete);
        runner.StartDialogue(GetNodeFor(CurrentNPC));
    }

    private void OnDialogueComplete()
    {
        if (CurrentNPC != null)
        {
            string npcName = CurrentNPC.npcName;
            talkedTo.Add(npcName);
            if (GetPhase(CurrentNPC) == NPC_Data.dialogPhase.end) doneTalking.Add(npcName);

            int area = System.Array.FindIndex(AreaFinishers, v => IgnoreCase.Equals(v, npcName));
            if (area >= 0 && doneTalking.Contains(npcName)) finishedAreas.Add(SceneOrder[area]);
        }
        EndConversation();
    }

    private void RestorePlayerPosition()
    {
        hasReturnPosition = false;
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player != null) MovePlayer(player, returnPosition, returnFlipX);
    }

    private void MovePlayer(PlayerMovement player, Vector3 pos, bool flipX)
    {
        player.transform.position = pos;
        if (player.rb != null)
        {
            player.rb.position = pos;
            player.rb.linearVelocity = Vector2.zero;
        }
        if (player.spriteRenderer != null) player.spriteRenderer.flipX = flipX;

        Camera cam = Camera.main;
        if (cam != null) cam.transform.position = new Vector3(pos.x, cam.transform.position.y, cam.transform.position.z);
    }

    // Called by SceneExit. dir = +1 for the next area, -1 for the previous one.
    public void GoToNeighborScene(int dir)
    {
        if (changingScene || CurrentNPC != null) return;

        int index = System.Array.IndexOf(SceneOrder, SceneManager.GetActiveScene().name);
        int next = index + dir;
        if (index < 0 || next < 0 || next >= SceneOrder.Length) return;   // Sandbox has no left, Tower has no right
        if (dir > 0 && !IsAreaFinished(SceneOrder[index])) return;

        LoadArea(SceneOrder[next], dir);
    }

    // Map travel. A later area = arrive at the left edge, an earlier one = the right edge.
    public void TravelTo(string sceneName)
    {
        if (changingScene || CurrentNPC != null) return;
        string here = SceneManager.GetActiveScene().name;
        if (!IsAreaOpen(sceneName) || here == sceneName) return;

        int from = System.Array.IndexOf(SceneOrder, here);
        int to = System.Array.IndexOf(SceneOrder, sceneName);
        LoadArea(sceneName, (from < 0 || to < 0) ? 0 : (to > from ? 1 : -1));
    }

    private void LoadArea(string sceneName, int dir)
    {
        changingScene = true;
        arrivingDirection = dir;
        hasReturnPosition = false;
        ScreenFade.LoadScene(sceneName);
    }

    // Puts Lola just inside the edge she walked in from (left edge if she was going right). Keeps her height.
    private void PlacePlayerAtEntrance(int dir)
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        if (player == null) return;

        SceneExit.Side entranceSide = dir > 0 ? SceneExit.Side.Left : SceneExit.Side.Right;
        SceneExit exit = System.Array.Find(FindObjectsByType<SceneExit>(FindObjectsSortMode.None), e => e.ExitSide == entranceSide);
        Collider2D edge = exit != null ? exit.GetComponent<Collider2D>() : null;
        if (edge == null) return;

        Collider2D playerCol = player.GetComponent<Collider2D>();
        float gap = (playerCol != null ? playerCol.bounds.extents.x : 0.5f) + 0.75f;
        Vector3 pos = player.transform.position;
        pos.x = dir > 0 ? edge.bounds.max.x + gap : edge.bounds.min.x - gap;
        MovePlayer(player, pos, dir < 0);
    }

    // reads a true/false yarn variable like $kevin_won (empty = true)
    public bool YarnBool(string variable)
    {
        if (string.IsNullOrEmpty(variable)) return true;
        if (!variable.StartsWith("$")) variable = "$" + variable;
        return variableStorage != null && variableStorage.TryGetValue(variable, out bool value) && value;
    }

    public bool HasTalkedTo(NPC_Data npc) => npc != null && talkedTo.Contains(npc.npcName);
    public bool IsDoneTalking(NPC_Data npc) => npc != null && doneTalking.Contains(npc.npcName);
    public bool IsAreaFinished(string sceneName) => unlockAllAreas || finishedAreas.Contains(sceneName);
    public bool HasVisited(string sceneName) =>
        visitedAreas.Contains(sceneName) || SceneManager.GetActiveScene().name == sceneName;

    // an area shows on the map (and you can travel there) once the area before it is finished
    public bool IsAreaOpen(string sceneName)
    {
        int index = System.Array.IndexOf(SceneOrder, sceneName);
        if (index < 0) return false;
        return index == 0 || HasVisited(sceneName) || IsAreaFinished(SceneOrder[index - 1]);
    }

    public NPC_Data.dialogPhase GetPhase(NPC_Data npc)
    {
        if (npc != null && npcPhases.TryGetValue(npc.npcName, out var phase)) return phase;
        return NPC_Data.dialogPhase.start;
    }

    private string GetNodeFor(NPC_Data npc)
    {
        npc.currentPhase = GetPhase(npc);
        bool ending = npc.currentPhase == NPC_Data.dialogPhase.end && !string.IsNullOrEmpty(npc.endingNode);
        return ending ? npc.endingNode : npc.startingNode;
    }

    private void StorePhase(string npcName, string phase)
    {
        if (string.IsNullOrEmpty(npcName)) return;
        if (!System.Enum.TryParse(phase, true, out NPC_Data.dialogPhase parsed))
        {
            Debug.LogWarning("Unknown phase '" + phase + "'. Use start, game or end.");
            return;
        }
        npcPhases[npcName] = parsed;
        if (CurrentNPC != null && IgnoreCase.Equals(CurrentNPC.npcName, npcName)) CurrentNPC.currentPhase = parsed;
    }

    [YarnCommand("unlock_map")]
    public static void UnlockMap() { if (Instance != null) Instance.MapUnlocked = true; }

    [YarnCommand("back_to_title")]
    public static void BackToTitle() { if (Instance != null) Instance.ReturnScene = "StartingScreen"; }

    [YarnCommand("set_phase")]
    public static void SetPhase(string phase)
    {
        if (Instance != null && Instance.CurrentNPC != null) Instance.StorePhase(Instance.CurrentNPC.npcName, phase);
    }

    [YarnCommand("set_phase_for")]
    public static void SetPhaseFor(string npcName, string phase) { if (Instance != null) Instance.StorePhase(npcName, phase); }
}
