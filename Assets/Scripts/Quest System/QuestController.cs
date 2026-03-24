using Unity.Multiplayer.Center.Common;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEditor.SceneManagement;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; set; }

    public List<QuestProgress> activeQuests = new();

    private QuestUI questUI;

    public List<string> handinQuestIDs = new();

    private int objectivesComplete;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindObjectOfType<QuestUI>();
        InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuests;
    }

    public void AcceptQuest(Quest quest)
    {

        if (IsQuestActive(quest.questID)) return;
        activeQuests.Add(new QuestProgress(quest));
        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
    }

    public bool IsQuestActive(string questId) => activeQuests.Exists(q => q.QuestID == questId);

    public bool IsQuestCompleted(string questId)
    {
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questId);
        return quest != null && quest.objectives.TrueForAll(o => o.isCompleted); //return true if all objectives are completed
    }

    public void CheckInventoryForQuests() 
    {
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();
        
        foreach(QuestProgress quest in activeQuests)
        {

            foreach(QuestObjective questObjective in quest.objectives)
            {
                if(questObjective.type != ObjectiveType.Collect) continue;
                if (!int.TryParse(questObjective.objectiveID, out int itemID)) continue;
                int newAmount = itemCounts.TryGetValue(itemID, out int count) ? Mathf.Min(count, questObjective.requiredAmount) : 0;

                if(questObjective.currentAmount != newAmount)
                {

                    questObjective.currentAmount = newAmount;
                }
            }
        }
        questUI.UpdateQuestUI();
    }
    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activeQuests = savedQuests ?? new(); //loads saved quest or if null makes one
        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
    }
    public void HandInQuest(string questId)
    {
        Debug.Log("QUEST CONTROLLER: Quest being handed in");
        //remove any items (inventory system not implemented
        if (!RemoveRequiredItemsFromInventory(questId))
        {
            return;
        }

        //give player reward (reputation)


        //remove quest from log
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questId);
        if (quest != null)
        {
            handinQuestIDs.Add(questId);
            activeQuests.Remove(quest);
            questUI.UpdateQuestUI();
        }
    }

    public bool IsQuestHandedIn(string questId)
    {
        return handinQuestIDs.Contains(questId);
    }

    public bool RemoveRequiredItemsFromInventory(string questId)
    {
         QuestProgress quest = activeQuests.Find(q => q.QuestID == questId); //finds quest
        if(quest == null) return false;
        
        Dictionary<int, int> requiredItems = new();
        
        //Item requirements for objectives
        foreach(QuestObjective objective in quest.objectives)
        {   
            if(objective.type == ObjectiveType.Collect && int.TryParse(objective.objectiveID, out int itemID))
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
                return false; //not enough items to complete the quest
            }
        }

        //remove required items from inventory
        foreach(var itemRequirement in requiredItems)
        {
            //remove items from inventroy
            InventoryController.Instance.RemoveItemsFromInventory(itemRequirement.Key, itemRequirement.Value);
            
        }
        
        return true;
    }


}
