using Unity.VisualScripting;
using UnityEngine;

public class CatchBirds : MonoBehaviour
{
    public Quest quest;
    public GameObject interaction;
    private bool triggerInteraction;
    private GameObject birdGroup;

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            if (QuestController.Instance.IsQuestActive(quest.questID))
            {
                interaction.SetActive(true);
                triggerInteraction = true;

            }
        }
    }


    private void Update()
    {
        if (triggerInteraction)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log($"Removing bird group");
                birdGroup = this.gameObject;
                QuestController.Instance.CompletedCustomObjective(quest);
                birdGroup.SetActive(false);
                interaction.SetActive(false);
            }
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            interaction.SetActive(false);
        }

    }
}
