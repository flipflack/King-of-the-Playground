using UnityEngine;
using UnityEngine.SceneManagement;

public class NextAreaArrow : MonoBehaviour
{
    public GameObject bubble;
    public float hideDistance = 6f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        GameObject arrow = Instantiate(Resources.Load<GameObject>("UI/NextAreaArrow"));
        DontDestroyOnLoad(arrow);
    }

    private void Update()
    {
        bubble.SetActive(AreaIsDone() && !LolaIsNearRightEdge());
    }

    private bool AreaIsDone()
    {
        GameManager game = GameManager.Instance;
        string[] areas = GameManager.SceneOrder;
        int here = System.Array.IndexOf(areas, SceneManager.GetActiveScene().name);

        if (game == null || here == -1 || here == areas.Length - 1)
            return false;

        return game.IsAreaFinished(areas[here]) && !game.HasVisited(areas[here + 1]);
    }

    private bool LolaIsNearRightEdge()
    {
        PlayerMovement lola = FindAnyObjectByType<PlayerMovement>();
        if (lola == null)
            return false;

        foreach (SceneExit exit in FindObjectsByType<SceneExit>(FindObjectsSortMode.None))
        {
            float distance = exit.GetComponent<Collider2D>().bounds.min.x - lola.transform.position.x;
            if (exit.ExitSide == SceneExit.Side.Right && distance < hideDistance)
                return true;
        }
        return false;
    }
}
