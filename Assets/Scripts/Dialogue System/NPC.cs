using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPC : MonoBehaviour
{
     public NPCDialogue dialogueData;

    private DialogueController dialogueUI;
    [HideInInspector]public int dialogueIndex;
    private bool isTyping;
    public bool isDialogueActive;

    private enum QuestState { notStarted, inProgress, completed }
    private QuestState questState = QuestState.notStarted;

    private ReputationManager reputationManager;
    private GameObject player;
    private CatFreed catFreed;

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
        isDialogueActive = false;
        
        player = GameObject.Find("Player");
        reputationManager = player.GetComponent<ReputationManager>();
        if(this.gameObject.name == "Black Cat") catFreed = this.GetComponent<CatFreed>();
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
        //check if a quest requires to speak to this npc that is not the quest given by this npc
        foreach(QuestProgress quest in QuestController.Instance.activeQuests)
        {
           foreach(QuestObjective objective in quest.objectives)
           {
                if(objective.type == ObjectiveType.Talk && objective.objectiveID == this.gameObject.name+"Chat")
                {

                    QuestController.Instance.CompleteTalkingObjective(quest.quest);
                }
            }
        }
        //sync quest data
        SyncQuestState();

        //set dialogue based on quest
        if (reputationManager.currentReputation < dialogueData.reputationThreshold)
        {

            dialogueIndex = dialogueData.lowRepIndex;
        }
        else if (questState == QuestState.notStarted)
        {
            dialogueIndex = dialogueData.highRepIndex;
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
            QuestController.Instance.CheckReputationForQuests();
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
        if (questState == QuestState.completed && !QuestController.Instance.IsQuestHandedIn(dialogueData.quest.questID))
        {
            HandleQuestCompletion(dialogueData.quest);
        }
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
    }
    void HandleQuestCompletion(Quest quest)
    {
        RewardsController.Instance.GiveQuestRewards(quest);
        QuestController.Instance.HandInQuest(quest.questID);

    }

}
