using UnityEngine;

public class BuildingInteraction : MonoBehaviour
{
    private bool playerDetection;
    public GameObject interactionPrompt;
    public Vector3 teleportLocation;
    public Quaternion teleportRotation;
    private GameObject player;

    public bool givesQuest;
    public bool completesQuest;

    public Quest[] questToGive;
    public Quest questToComplete;

    [Header("End Game")]
    public bool endsGame;
    public Quest endQuest;
    public int requiredReputation;
    private ReputationManager reputationManager;

    private void Start()
    {
        interactionPrompt.SetActive(false);
        reputationManager = FindAnyObjectByType<ReputationManager>();

    }
    private void Update()
    {
        if (playerDetection)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                interactionPrompt.SetActive(false);
                Enter();
            }

        }
    }

    public void Enter()
    {
        player.transform.position = teleportLocation;
        player.transform.rotation = teleportRotation;

        if (endsGame && QuestController.Instance.IsQuestActive(endQuest.questID) && reputationManager.currentReputation >= requiredReputation)
        {
            Debug.Log("Game Ended");
            //disable movement

            //trigger end pop up with quit option
        }

        if (completesQuest)
        {
            Debug.Log("Completed Quest: " + questToComplete.questName);
            QuestController.Instance.CompletedCustomObjective(questToComplete);
        }

        if (givesQuest)
        {
            for (int i = 0; i < questToGive.Length; i++)
            {
                QuestController.Instance.AcceptQuest(questToGive[i]);
            }
        }

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            player = other.gameObject;
            playerDetection = true;
            interactionPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            playerDetection = false;
            interactionPrompt.SetActive(false);
        }
    }
}
