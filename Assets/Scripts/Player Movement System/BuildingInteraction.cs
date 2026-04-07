using Unity.VisualScripting;
using UnityEngine;

public class BuildingInteraction : MonoBehaviour
{
    private bool playerDetection;
    public GameObject interactionPrompt;
    public Vector3 teleportLocation;
    public Quaternion teleportRotation;
    public GameObject player;

    public bool givesQuest;
    public bool completesQuest;

    public Quest[] questToGive;
    public Quest questToComplete;

    public GameObject areaToLoad;
    public GameObject areaToUnload;

    [Header("End Game")]
    public bool endsGame;
    public Quest endQuest;
    public int requiredReputation;
    private ReputationManager reputationManager;

    private PlayerMovement playerMovement;
    private FirstPersonLook playerLook;
    public NPC npcScript;
    public GameObject endScene;
    private void Start()
    {
        interactionPrompt.SetActive(false);
        reputationManager = FindAnyObjectByType<ReputationManager>();
        playerMovement = player.GetComponent<PlayerMovement>();
        playerLook = player.GetComponentInChildren<FirstPersonLook>();
        NPC npcScript = GetComponent<NPC>();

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
        if(areaToLoad != null)  areaToLoad.SetActive(true);
        if(areaToUnload != null) areaToUnload.SetActive(false);

        if (endsGame && QuestController.Instance.IsQuestActive(endQuest.questID))
        {
            Debug.Log("End game");
            //disable movement
            playerMovement.enabled = false;
            playerLook.enabled = false;
            //trigger end pop up with quit option
            endScene.SetActive(true);
            npcScript.StartDialogue();
            //activate end game collision

            //disable this
            this.enabled = false;
            return;
        }
        Debug.Log("No end game");
        if (completesQuest)
        {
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
