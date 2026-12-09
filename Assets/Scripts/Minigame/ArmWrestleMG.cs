using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ArmWrestleMG : MonoBehaviour
{
    //float for "npc" that constantly goes down on an update 
    //the player presses space that increases the float at a slightly higher speed than the npc
    //checking a certian treshold for winning
    //arm (rectangle) that moves left or right to display who is winning. Updates with float value

    private float wrestleMatch = 0;
    private float playerPower = 1.5f;
    private float playerOG2 = 1f;
    //private float playerOG1 = 2f;
    public float bullyPower = 2.6f;
    //private float delay = 5f;
    //private float timeSinceSpacePressed = 0f;
    //public TextMeshProUGUI matchCount;
    public GameObject arm;
    //public bool isAFK = false;

    private bool gameActive = false;
    private Minigame minigame;
    public bool playedGame1 = false;
    private bool bossMode = false;
    private void Awake()
    {
        minigame = GetComponent<Minigame>();
    }

    //called in minigame.resetstate()
    public void ResetArmWrestleGame()
    {
        gameActive = false;

        wrestleMatch = 0;
        bossMode = BossDifficulty.IsBossPhase;
        //playerPower = playerOG1;
        bullyPower = 2.6f;
        arm.transform.rotation = Quaternion.identity;
        if (bossMode)
        {
            //Boss difficulty
            bullyPower = 3.2f;

            if (playedGame1)
            {
                playerPower = 1.3f;
            }
            else
            {
                playerPower = 1f;
            }
        }
        else
        {
            //Regular difficulty
            bullyPower = 2.8f;

            if (playedGame1)
            {
                playerPower = playerOG2;
            }
            else
            {
                playerPower = 1.5f;
            }
        }
    }
 
    public void StartArmWrestleGame()
    {
        gameActive = true;
    }
    public void Update()
    {
        if (!gameActive || minigame.IsFinished)
            return;

        wrestleMatch -= bullyPower * Time.deltaTime;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            wrestleMatch += playerPower;
            CheckScore();
        }

        arm.transform.rotation =
            Quaternion.Euler(0f, 0f, wrestleMatch * 2);
    }

    private void CheckScore()
    {
        //Debug.Log("game complete" + playedGame1);
        if (wrestleMatch <= -35)
        {
            playedGame1 = true;
            Debug.Log("lose");
            gameActive = false;
            minigame.Complete(false);
        }
        if (wrestleMatch >= 35)
        {
            playedGame1 = true;
            Debug.Log("win");
            gameActive = false;
            minigame.Complete(true);
        }
    }
}

