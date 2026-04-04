using UnityEngine;
using UnityEngine.SceneManagement;

public class EndGameController : MonoBehaviour
{
    public NPC npcScript;
    public int dialogueIndexToGiveQuest;

    void Update()
    {
        if (npcScript.dialogueIndex == dialogueIndexToGiveQuest)
        {
            SceneManager.LoadScene("Main Menu");
        }
    }
}
