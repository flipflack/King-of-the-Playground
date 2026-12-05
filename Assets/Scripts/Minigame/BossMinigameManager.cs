using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public class BossMinigameManager : MonoBehaviour
{
    public MinigameSettings mgEnum;
    public MinigameManager minigameManager;

    private List<MinigameType> GetRandomMinigame()
    {
        List<MinigameType> avaliableMG = new List<MinigameType>();

        foreach (MinigameType type in System.Enum.GetValues(typeof(MinigameType)))
        {
            if (type != MinigameType.sewing || type != MinigameType.sewing2)
            {
                avaliableMG.Add(type);
            }
        }

        for (int i = 0; i < avaliableMG.Count; i++)
        {
            int randomMG = Random.Range(i, avaliableMG.Count);

            MinigameType mg = avaliableMG[i];
            avaliableMG[i] = avaliableMG[randomMG]; 
            avaliableMG[randomMG] = mg;
        }
        return avaliableMG.GetRange(0, 4);
    }

    public IEnumerator RunBossPhase()
    {
        List<MinigameType> selectedMinigames = GetRandomMinigame();

        foreach(MinigameType minigame in selectedMinigames)
        {
            yield return minigameManager.RunMinigame(minigame);
        }
    }

    [YarnCommand ("boss_phase")]
    public IEnumerator BossPhaseCmd()
    {
        yield return RunBossPhase();
    }
}
