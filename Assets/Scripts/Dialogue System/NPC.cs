using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
    public NPCDialogue dialogueData;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;


    private int dialogueIndex;
    private bool isTyping, isDialogueActive;
    private bool gamePaused;



    private void Update()
    {
        if(isDialogueActive && !isTyping && Input.GetKeyDown(KeyCode.Return))
        {
            NextLine();
        }
    }
    public bool CanInteract() {
        return !isDialogueActive;
    }
    public void Interact()
    {
        if (dialogueData == null || PauseMenu.isGamePaused && !isDialogueActive) return;

        if (isDialogueActive)
        {
            NextLine();
        }
        else
        {
            StartDialogue();
        }
    }

    public void StartDialogue()
    {
        isDialogueActive = true;
        dialogueIndex = 0;
        Debug.Log("Starting dialogue with " + dialogueData.npcName);
        nameText.text = dialogueData.npcName;

        dialoguePanel.SetActive(true);
        dialogueText.gameObject.SetActive(true);
        //pausegame

        StartCoroutine(TypeLine());
    }
    IEnumerator TypeLine() 
    {
        isTyping = true;
        dialogueText.SetText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }
        dialogueIndex++;
        isTyping = false;
        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
     }

    public void NextLine()
    {
        if (isTyping) {
            StopAllCoroutines();
            dialogueText.SetText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }
        else if (dialogueIndex < dialogueData.dialogueLines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else 
        {
            EndDialogue();
        }


    }
    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueText.SetText("");
        dialoguePanel.SetActive(false);
        //unpause game
    }

}
