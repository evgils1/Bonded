using Unity.Multiplayer.Center.Common;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor.SceneManagement;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; set; }

    public List<QuestProgress> activeQuests = new();

    private QuestUI questUI;

    private List<string> handinQuestIDs = new();

    private int objectivesComplete;
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindObjectOfType<QuestUI>();
    }

    public void AcceptQuest(Quest quest)
    {

        if (IsQuestActive(quest.questID)) return;
        activeQuests.Add(new QuestProgress(quest));

        questUI.UpdateQuestUI();
    }

    public bool IsQuestActive(string questId) => activeQuests.Exists(q => q.QuestID == questId);

    //check if quest objective is completed, if so, mark quest as completed and update quest log
  /*  public void CheckQuestCompletion(string questId)
    {
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questId);
        Debug.Log("Checking objective completion: " + quest.objectives.Count);
        for (int i = 0; quest.objectives.Count > i; i++)
        {
            if (quest.objectives[i].currentAmount == quest.objectives[i].requiredAmount)
            {
                objectivesComplete++;
            }
        }

        if(objectivesComplete == quest.objectives.Count - 1)
        {
            Debug.Log("All objectives Compeleted");
            

        }
    }
  */

    public bool IsQuestCompleted(string questId)
    {
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questId);
        return quest != null && quest.objectives.TrueForAll(o => o.isCompleted);
    }

    public void HandInQuest(string questId)
    {
        //remove any items (inventory system not implemented


        //give player reward (reputation)


        //remove quest from log
    }

    /*public bool RemoveRequiredItemsFromInventory(string questId)
    {
         QuestProgress quest = activeQuests.Find(q => q.QuestID == questId); //finds quest
        if(quest == null) return false;
        
        Dictionary<int, int> requiredItems = new();
        
        //Item requirements for objectives
        foreach(QuestObjective objective in quest.objectives)
        {   
            if(objective.type == ObjectiveType.Collect && int.TryParse(objective.objectiveId), out int itemID))
            {
                requiredItems[itemID] = objective.requiredAmount;
            }
        }

    //verify
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        foreach(var item in requiredItems)
        {
            if(itemCounts.GetValueOrDefault(item.Key) < item.Value)
            {
                return false;
            }
        }

        //remove required items from inventory
        foreach(var itemRequirement in requiredItems)
        {
            //remove items from inventroy
            //will be in invetory controller.
            
        }
        
        return true;
    }*/
}
