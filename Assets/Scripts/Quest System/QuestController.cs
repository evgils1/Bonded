using Unity.Multiplayer.Center.Common;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor.SceneManagement;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }

    public List<QuestProgress> activeQuests = new();

    private QuestUI questUI;

    private List<string> handinQuestIDs = new();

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
}
