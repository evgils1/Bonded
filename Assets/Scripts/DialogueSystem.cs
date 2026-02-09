using UnityEngine;

public class DialogueSystem : MonoBehaviour
{
    bool playerDetection = false;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject interactionText;

    private void Update()
    {
        if(playerDetection)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Interacting with NPC");
                // Here you would trigger your dialogue system, such as opening a dialogue UI or starting a conversation.
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.name == "Player")
        { 
            Debug.Log(interactionPrompt.name);
            playerDetection = true;
            interactionPrompt.SetActive(true);
            interactionText.SetActive(true);
            Debug.Log("Player detected");
        }
    }

    private void OnTriggerExit(Collider other)
        {
            if(other.name == "Player")
            {
                playerDetection = false;
                interactionPrompt.SetActive(false);
                interactionText.SetActive(false);
                Debug.Log("Player left");
            }
    }
}
