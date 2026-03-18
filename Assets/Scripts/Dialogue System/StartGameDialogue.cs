using UnityEngine;

public class StartGameDialogue : MonoBehaviour
{
    bool playerDetection = false;
    [Header("Interaction Prompt")]
    [SerializeField] PauseMenu pauseMenu;


    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialogueBackground;
    [SerializeField] private GameObject dialogueText;
    [SerializeField] private GameObject dialoguePrompt;

    [HideInInspector]
    public NPC NPCScript;
    



    private void Start()
    {
        dialogueBackground.SetActive(false);
        dialogueText.SetActive(false);
        dialoguePrompt.SetActive(false);

    }
    private void Update()
    {
        if (playerDetection)
        {
            Debug.Log("Interact called");
            NPCScript.Interact();
            this.GetComponent<StartGameDialogue>().enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            Debug.Log("Player detected");
            playerDetection = true;
            NPCScript = this.GetComponent<NPC>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            playerDetection = false;
        }
    }

}
