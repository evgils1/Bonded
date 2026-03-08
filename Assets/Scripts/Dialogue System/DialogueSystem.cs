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
    [SerializeField] private GameObject dialoguePrompt;


    private static bool isGamePaused;
    private NPC NPCScript;




    private void Start()
    {
        interactionPrompt.SetActive(false);
        dialogueBackground.SetActive(false);
        dialogueText.SetActive(false);
        dialoguePrompt.SetActive(false);

    }
    private void Update()
    {
        if (playerDetection)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Interacting with NPC");
                // Here you would trigger your dialogue system, such as opening a dialogue UI or starting a conversation.
                NPCScript.Interact();
            }
            
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            Debug.Log(interactionPrompt.name);
            playerDetection = true;
            interactionPrompt.SetActive(true);
            NPCScript = this.transform.parent.GetComponent<NPC>();
            Debug.Log("Player detected");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            playerDetection = false;
            interactionPrompt.SetActive(false);
            Debug.Log("Player left");
        }
    }

    /*private void OpenDialogue()
    {
        PauseMenu.isGamePaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        //disable player movement & player look & unlock cursor
        //enable dialogue UI
        dialogueBackground.SetActive(true);
        dialogueText.SetActive(true);
        dialoguePrompt.SetActive(true);
        interactionPrompt.SetActive(false);

    }

    private void CloseDialogue()
    {
        PauseMenu.isGamePaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //enable player movement & player look & lock cursor
        //disable dialogue UI
        dialogueBackground.SetActive(false);
        dialogueText.SetActive(false);
        dialoguePrompt.SetActive(false);
    }*/
}
