using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// "Leave Playground" button on the map. Grows on hover (from HoverGrow),
// and goes back to the home screen when clicked.
public class QuitButton : HoverGrow, IPointerClickHandler
{
    public string homeScene = "StartingScreen";

    public void OnPointerClick(PointerEventData eventData)
    {
        // Leaving the playground ends this playthrough, so forget the progress.
        // The next area scene brings its own fresh GameManager.
        if (GameManager.Instance != null) Destroy(GameManager.Instance.gameObject);
        SceneManager.LoadScene(homeScene);
    }
}
