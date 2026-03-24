using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;


[CreateAssetMenu(menuName = "Quest System/Quest")]
public class Quest : ScriptableObject
{
    public string questID;
    public string questName;
    public string description;
    public List<QuestObjective> objectives;
    public List<QuestReward> rewards;

    private void OnValidate()
    {
        Debug.Log("Validating Quest: " + questName);
        if (string.IsNullOrEmpty(questID))
        {
            questID = questName + System.Guid.NewGuid().ToString();
        }
    }
}

    [System.Serializable]
    public class QuestObjective
    {
        public string objectiveID; //match with other ids to track progress
        public string description;
        public ObjectiveType type;
        public int requiredAmount;
        public int currentAmount;


        public bool isCompleted => currentAmount >= requiredAmount;
    }
    public enum ObjectiveType{Collect,Explore,Talk,Custom};

    [System.Serializable]
    public class QuestProgress
    {
        public Quest quest;
        public List<QuestObjective> objectives;

        public QuestProgress(Quest quest)
        {
            this.quest = quest;
            objectives = new List<QuestObjective>();
            

            //deep copy
            foreach (var obj in quest.objectives)
            {
                objectives.Add(new QuestObjective
                {
                    objectiveID = obj.objectiveID,
                    description = obj.description,
                    type = obj.type,
                    requiredAmount = obj.requiredAmount,
                    currentAmount = 0
                });
                
            }
        }
        public bool isCompleted => objectives.TrueForAll(o => o.isCompleted);

        public string QuestID => quest.questID;

    
    }
[System.Serializable]
public class QuestReward 
{ 
    public RewardType type;
    public int rewardID;
    public int amount = 1;
}

public enum RewardType { Item,Reputation,Custom}
