using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// "Leave Playground" button on the map: back to the start menu.
public class QuitButton : HoverGrow, IPointerClickHandler
{
    public string homeScene = "StartingScreen";

    public void OnPointerClick(PointerEventData eventData)
    {
        // ends this playthrough, so forget the progress
        if (GameManager.Instance != null) Destroy(GameManager.Instance.gameObject);
        SceneManager.LoadScene(homeScene);
    }
}
