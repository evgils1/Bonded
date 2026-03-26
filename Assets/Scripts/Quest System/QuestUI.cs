using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using TMPro;
using Unity.VisualScripting;



public class QuestUI : MonoBehaviour
{
    public Transform questListContent;
    public GameObject questEntryPrefab;
    public GameObject objectiveTextPrefab;

    private List<QuestProgress> testQuests = new();

    void Start()
    {
        UpdateQuestUI();
    }

    public void UpdateQuestUI()
    {
        //destroy existing entries
        foreach (Transform child in questListContent)
        {
            Destroy(child.gameObject);
        }

         foreach (var quest in QuestController.Instance.activeQuests)
         {
            if (quest == null) Debug.Log("Quest was deleted on startup");
            else Debug.Log($"Quest description: {quest.quest.description}");    
             GameObject entry = Instantiate(questEntryPrefab, questListContent);
             TMP_Text questNameText = entry.transform.Find("QuestName").GetComponent<TMP_Text>();
             Transform objectiveList = entry.transform.Find("Objective List");

             questNameText.text = quest.quest.description;

             foreach (var objective in quest.objectives)
             {
                GameObject objTextGO = Instantiate(objectiveTextPrefab, objectiveList);
                TMP_Text objText = objTextGO.GetComponent<TMP_Text>();
                objText.text = $"{objective.description}: {objective.currentAmount}/{objective.requiredAmount}";
                if (objective.requiredAmount == 1)
                {
                    objText.text = $"{objective.description}: {(objective.isCompleted ? "Completed" : "Incomplete")}";
                }
                else if (objective.requiredAmount > 1)
                {
                    objText.text = $"{objective.description}: {objective.currentAmount}/{objective.requiredAmount}";
                }
               
             }
         }

   
    }
}
