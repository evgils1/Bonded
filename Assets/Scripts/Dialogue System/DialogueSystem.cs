using UnityEngine;

public class DialogueSystem : MonoBehaviour
{
    bool playerDetection = false;
    [Header("Interaction Prompt")]
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] PauseMenu pauseMenu;


    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialogueBackground;
    [SerializeField] private GameObject dialogueText;
   // [SerializeField] private GameObject dialoguePrompt;

    [HideInInspector]
    public NPC NPCScript;




    private void Start()
    {
        interactionPrompt.SetActive(false);
        dialogueBackground.SetActive(false);
        dialogueText.SetActive(false);
      //  dialoguePrompt.SetActive(false);

    }
    private void Update()
    {
        if (playerDetection)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                interactionPrompt.SetActive(false);
                NPCScript.Interact();
            }
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            if (this.enabled)
            {
                playerDetection = true;
                interactionPrompt.SetActive(true);
                NPCScript = this.transform.parent.GetComponent<NPC>();
            }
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
