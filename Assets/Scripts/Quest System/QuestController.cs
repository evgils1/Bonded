using UnityEngine;
using System.Collections.Generic;


public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; set; }

    public List<QuestProgress> activeQuests = new();

    private QuestUI questUI;

    public List<string> handinQuestIDs = new();

    private AudioSource completion;
    private AudioSource acceptQuest;
    private ReputationManager reputationManager;
    // track explored location IDs (used for Explore objectives)
    private readonly HashSet<string> exploredLocations = new();


    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        questUI = FindObjectOfType<QuestUI>();
        completion = GameObject.Find("Objective Complete").GetComponent<AudioSource>();
        InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuests;
        acceptQuest = GameObject.Find("Accept Quest").GetComponent<AudioSource>();
        reputationManager = FindObjectOfType<ReputationManager>();
    }

    public void AcceptQuest(Quest quest)
    {

        if (IsQuestActive(quest.questID)) return;
        activeQuests.Add(new QuestProgress(quest));
        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
        acceptQuest.Play();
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
    //method to update reputation based objectives, called from reputation manager when rep changes
    public void CheckReputationForQuests()
    {
        foreach(QuestProgress quest in activeQuests.ToArray())
        {
            foreach(QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.Custom || questObjective.objectiveID != "rep") continue;
                int newAmount = Mathf.Min(reputationManager.currentReputation, questObjective.requiredAmount);
                if (questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount;
                }
            }
            if (IsQuestCompleted(quest.QuestID))
            {
                HandInQuest(quest.QuestID);
            }
        }
        questUI.UpdateQuestUI();
    }

    public void CompletedCustomObjective(Quest quest)
    {
        foreach(QuestProgress questProgress in activeQuests.ToArray())
        {
            if (questProgress.QuestID != quest.questID) continue;
            foreach(QuestObjective questObjective in questProgress.objectives)
            {
                if (questObjective.type != ObjectiveType.Custom) continue;
                if(questObjective.objectiveID == "rep")
                {
                    questObjective.currentAmount = reputationManager.currentReputation;
                    questUI.UpdateQuestUI();
                }
                if(questObjective.currentAmount >= questObjective.requiredAmount) continue;
                questObjective.currentAmount++;
            }
            if(IsQuestCompleted(questProgress.QuestID))
            {
                HandInQuest(questProgress.QuestID);
            }
        }
        questUI.UpdateQuestUI();
    }

    public void CompleteTalkingObjective(Quest quest)
    {
        foreach(QuestProgress questProgress in activeQuests.ToArray())
        {
            if (questProgress.QuestID != quest.questID) continue;
            foreach(QuestObjective questObjective in questProgress.objectives)
            {
                if (questObjective.type != ObjectiveType.Talk) continue;
                if(questObjective.currentAmount >= questObjective.requiredAmount) continue;
                questObjective.currentAmount++;
            }
            if(IsQuestCompleted(questProgress.QuestID))
            {
                HandInQuest(questProgress.QuestID);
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
            RewardsController.Instance.GiveQuestRewards(quest.quest);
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

    public bool QuestActive(Quest quest)
    {
        foreach(QuestProgress activeQuest in activeQuests)
        {
            if(activeQuest.QuestID == quest.questID)
            {
                return true;
            }
        }
        return false;
    }
}
