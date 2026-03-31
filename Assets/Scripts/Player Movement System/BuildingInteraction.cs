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

        if (completesQuest)
        {
           //complete quest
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
