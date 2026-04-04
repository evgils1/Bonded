using UnityEngine;

public class TalkQuestRedemption : MonoBehaviour
{
    public int dialogueRedemptionIndex;
    public Quest questToComplete;

    public bool givesQuest;
    public Quest questToGive;
    public int dialogueIndexToGiveQuest;

    private NPC npcScript;

    private void Start()
    {
        npcScript = GetComponent<NPC>();

    }
    void Update()
    {
        if(npcScript.dialogueIndex == dialogueRedemptionIndex && QuestController.Instance.IsQuestActive(questToComplete.questID))
        {
            QuestController.Instance.CompleteTalkingObjective(questToComplete);
        }
        if (givesQuest && npcScript.dialogueIndex == dialogueIndexToGiveQuest)
        {
            Debug.Log("Giving quest: " + questToGive.questName);
            QuestController.Instance.AcceptQuest(questToGive);
            if(this.gameObject.name == "Black Cat")
            {
                this.gameObject.SetActive(false);
            }
        }
    }
}
