using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
     public NPCDialogue dialogueData;
    /*public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText, dialogueContinue;*/

    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping;
    public bool isDialogueActive;

    private enum QuestState { notStarted, inProgress, completed }
    private QuestState questState = QuestState.notStarted;

    private ReputationManager reputationManager;
    private GameObject player;

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
        isDialogueActive = false;
        
        player = GameObject.Find("Player");
        reputationManager = player.GetComponent<ReputationManager>();
    }

    private void Update()
    {
        if(isDialogueActive && !isTyping && Input.GetKeyDown(KeyCode.Space))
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
        //sync quest data
        SyncQuestState();

        //set dialogue based on quest
        if (reputationManager.currentReputation < dialogueData.reputationThreshold)
        {

            dialogueIndex = 0;
        }
        else if (questState == QuestState.notStarted)
        {
            dialogueIndex = 3;
        }
        else if (questState == QuestState.inProgress)
        {
            dialogueIndex = dialogueData.questInProgressIndex;
        }
        else if (questState == QuestState.completed)
        {
            dialogueIndex = dialogueData.questCompletedIndex;
        }

        isDialogueActive = true;


        dialogueUI.SetNPCInfo(dialogueData.npcName);
        dialogueUI.ShowDialogueUI(true);
        DisplayCurrentLine();
    }

    private void SyncQuestState()
    {
        if (dialogueData.quest == null) return;
        string questId = dialogueData.quest.questID;
        if(QuestController.Instance.IsQuestCompleted(questId) || QuestController.Instance.IsQuestHandedIn(questId))
        {
            Debug.Log($"NPC: has quest been handed in? {QuestController.Instance.IsQuestHandedIn(questId)} ");
            questState = QuestState.completed;

        }
        else if(QuestController.Instance.IsQuestActive(questId))
        {
            questState = QuestState.inProgress;
        }
        else
        {
            questState = QuestState.notStarted;
        }
    }
    IEnumerator TypeLine() 
    {
        isTyping = true;
        dialogueUI.SetDialogueText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }
     //   dialogueIndex++;
        isTyping = false;

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex] && !dialogueData.endDialogueLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
     }

    public void NextLine()
    {
        if (isTyping) {
            StopAllCoroutines();
            dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }
        //clear choices
        dialogueUI.ClearChoices();

        dialogueIndex++;
        //check endDialogueLines
        if(dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex] == true)
        {
            EndDialogue();
            Debug.Log("Dialogue ended at line index: " + dialogueIndex);
            return;
        }

        //check if choices & display
        foreach (DialogueChoice dialogueChoice in dialogueData.dialogueChoices)
        {
            if (dialogueChoice.dialogueIndex == dialogueIndex)
            {
                DisplayChoices(dialogueChoice);
                return;
            }
        }

        if (dialogueIndex < dialogueData.dialogueLines.Length)
        {
            //if anothre line exists, display it
            DisplayCurrentLine();
        }
        else 
        {
            EndDialogue();
        }
    }

    void DisplayChoices(DialogueChoice choice)
    {
        for (int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            bool givesQuest = choice.givesQuest[i];
            dialogueUI.CreateChoiceButton(choice.choices[i], ()=> ChooseOption(nextIndex, givesQuest));

        }
    }

    void ChooseOption(int nextIndex, bool givesQuest)
    {
        if (givesQuest)
        {
            QuestController.Instance.AcceptQuest(dialogueData.quest);
            questState = QuestState.inProgress;
        }
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }
    public void EndDialogue()
    {
        Debug.Log($"NPC: current quest state: {questState}, Questcontroller register: {QuestController.Instance.IsQuestHandedIn(dialogueData.quest.questID)}");
        if (questState == QuestState.completed && !QuestController.Instance.IsQuestHandedIn(dialogueData.quest.questID))
        {
            Debug.Log("NPC: quest completed & not processed yet");
            HandleQuestCompletion(dialogueData.quest);
        }
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
    }
    void HandleQuestCompletion(Quest quest)
    {
        Debug.Log("NPC: handling quest completion");
        RewardsController.Instance.GiveQuestRewards(quest);
        QuestController.Instance.HandInQuest(quest.questID);

    }

}
