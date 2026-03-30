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

    private AudioSource completion;
    // track explored location IDs (used for Explore objectives)
    private readonly HashSet<string> exploredLocations = new();

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindObjectOfType<QuestUI>();
        completion = GameObject.Find("Objective Complete").GetComponent<AudioSource>();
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
        
        foreach(QuestProgress quest in activeQuests.ToArray())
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

    public void CheckExploredForQuests()
    {
        // Update all active quests for Explore objectives based on exploredLocations
        foreach (QuestProgress quest in activeQuests.ToArray())
        {
            foreach (QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.Explore) continue;

                // For explore objectives we treat the objectiveID as the location/area id to check.
                // If the location has been explored, set currentAmount to 1 (or the required amount limit).
                bool explored = !string.IsNullOrEmpty(questObjective.objectiveID) && exploredLocations.Contains(questObjective.objectiveID);
                int newAmount = explored ? Mathf.Min(1, questObjective.requiredAmount) : 0;

                if (questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount;
                }
            }
            if (IsQuestCompleted(quest.QuestID))
            {
                HandInQuest(quest.QuestID);
                Debug.Log("Quest Complete");
            }
        }
        questUI?.UpdateQuestUI();
    }

    // Call this from your exploration logic (e.g. trigger when player enters an area)
    public void MarkLocationExplored(string locationID)
    {
        if (string.IsNullOrEmpty(locationID))
            return;

        // If this is a new explored location, update quests that depend on it
        if (exploredLocations.Add(locationID))
        {
            CheckExploredForQuests();
        }
    }
    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activeQuests = savedQuests ?? new(); //loads saved quest or if null makes one
        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
    }
    public void HandInQuest(string questId)
    {
        //remove any items (inventory system not implemented
        if (!RemoveRequiredItemsFromInventory(questId))
        {
            return;
        }
        //remove quest from log
        QuestProgress quest = activeQuests.Find(q => q.QuestID == questId);
        if (quest != null)
        {
            handinQuestIDs.Add(questId);
            activeQuests.Remove(quest);
            completion.Play();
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
