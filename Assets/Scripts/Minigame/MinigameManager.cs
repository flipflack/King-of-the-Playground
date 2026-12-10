using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Yarn.Unity;

// Lives in the Minigame scene. MinigameLoader (in Confrontation) loads that scene
// on top of the conversation, calls Play(), then unloads it again.
public class MinigameManager : MonoBehaviour
{
    //handles MINIGAME UI

    [SerializeField] private MinigameSettings[] minigames;

    //shared UI
    [SerializeField] private GameObject minigameBGCanvas;
    [SerializeField] private Slider timerBar;
    [SerializeField] private TextMeshProUGUI instructionsText;
    [SerializeField] private GameObject instructionsBanner;   // the banner picture behind the instructions
    [SerializeField] private TextMeshProUGUI countdownText;

    //yarnspinner dialogue (found at runtime, it's in the Confrontation scene)
    private DialogueRunner dialogueRunner;

    private MinigameSettings currentSettings;
    private Minigame currentMinigame;

    private float currentTime;
    private bool isRunning = false;

    private void Awake()
    {
        //hide all minigame UI when the scene switches
        minigameBGCanvas.SetActive(false);

        foreach (MinigameSettings settings in minigames)
        {
            settings.minigameCanvas.SetActive(false);
        }
        countdownText.gameObject.SetActive(false);
    }

    // called by MinigameLoader
    public IEnumerator Play(string gameName, DialogueRunner runner)
    {
        dialogueRunner = runner;
        if (!System.Enum.TryParse(
            gameName, true, out MinigameType selectedType))
        {
            Debug.LogError("Not a minigame type: " + gameName);
            yield break;
        }

        yield return RunMinigame(selectedType);
    }
    public IEnumerator RunMinigame(MinigameType selectedType)
    {
        //finds matching minigame settings
        bool found = false; 
        
        foreach (MinigameSettings settings in minigames)
        {
            if(settings.type == selectedType)
            {
                currentSettings = settings;
                found = true;
                break;
            }
        }

        //if this be broke
        if(!found)
        {
            Debug.Log("no settings found fix yo shit for: " + selectedType);
            yield break;
        }
        if(currentSettings.minigameCanvas == null || currentSettings.minigame == null)
        {
            Debug.Log("missing references for: " + selectedType);
            yield break;
        }

        isRunning = true;

        currentMinigame = currentSettings.minigame;

        //turning on everything for the selected mg
        minigameBGCanvas.SetActive(true);
        instructionsText.text = currentSettings.instructions;

        // James's minigames: players already know them, so James's progress bar takes the banner's spot
        bool showInstructions = !BossDifficulty.IsBossPhase;
        instructionsText.gameObject.SetActive(showInstructions);
        if (instructionsBanner != null) instructionsBanner.SetActive(showInstructions);
        currentSettings.minigameCanvas.SetActive(false);
        currentTime = currentSettings.gameTime;
        if (BossDifficulty.IsBossPhase && currentSettings.type == MinigameType.arm) currentTime += 3f;   // James's arm wrestle gets 3 extra seconds

        if(timerBar != null)
        {
            timerBar.maxValue = currentTime;
            timerBar.value = currentTime;
        }

        currentMinigame.ResetState();

        //start the game 
        yield return StartCoroutine(StartCountdown());

        currentSettings.minigameCanvas.SetActive(true);
        currentMinigame.StartGame();

        //start game timer
        while (!currentMinigame.IsFinished && currentTime >0)
        {
            currentTime -= Time.deltaTime;
            if (timerBar != null) timerBar.value = Mathf.Max(0, currentTime);

            yield return null;
        }

        //if time runs out lose
        if(!currentMinigame.IsFinished)
        {
            currentMinigame.Complete(false);
        }

        //tell ys the results
        if (dialogueRunner != null && dialogueRunner.VariableStorage != null)
        {
            dialogueRunner.VariableStorage.SetValue("$minigame_won", currentMinigame.DidPlayerWin);
        }
        Debug.Log("Minigame result: " + currentMinigame.DidPlayerWin);
        MusicManager.PlayResult(currentMinigame.DidPlayerWin);

        yield return new WaitForSeconds(1f);

        //turn everything off after mg done
        currentSettings.minigameCanvas.SetActive(false);
        minigameBGCanvas.SetActive(false);
        countdownText.gameObject.SetActive(false);
        isRunning = false;
    }

    private IEnumerator StartCountdown()
    {
        countdownText.gameObject.SetActive(true);
        int count = 3;

        while(count > 0)
        {
            countdownText.text = count.ToString();
            yield return new WaitForSeconds(1f);
            count--;
        }

        countdownText.text = currentSettings.countdownPrompt;
        yield return new WaitForSeconds(1f);

        countdownText.gameObject.SetActive(false);
        
    }
    
    //randomize james part
    //do a dice roll of 5 in yarn spinner 
    //match that int to the string in minigames enum
    //have that then pass through the command and turn on the right minigame

}