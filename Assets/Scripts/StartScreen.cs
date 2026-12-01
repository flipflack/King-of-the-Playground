using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreen : MonoBehaviour
{
    //scene the Start button loads (must be in File > Build Profiles > Scene List)
    [SerializeField] private string firstScene = "(Tutorial) PixieDust Sandbox";

    public void StartGame()
    {
        SceneManager.LoadScene(firstScene);
    }
}
