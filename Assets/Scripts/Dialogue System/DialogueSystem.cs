using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using Unity.VisualScripting;
using DialogSystem.Runtime.Core;

public class DialogueSystem : MonoBehaviour
{
    bool playerDetection = false;
    [Header("Interaction Prompt")]
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private GameObject interactionText;
    [SerializeField] PauseMenu pauseMenu;


    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialogueBackground;
    private static bool isGamePaused;


    public NPCDialogue dialogueData;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText;
    public Image npcPortrait;
    private AudioSource voice;

    private int dialogueIndex;
    private bool isTyping, isDialogueActive;
    private string target;

    [Header("Reputation")]
    public ReputationManager reputationManager;
    private int reputationThreshold;

    [Header("Player")]
    public PlayerMovement playerMovement;
    public FirstPersonLook firstPersonLook;



    private void Start()
    {
        voice = GetComponent<AudioSource>();
        interactionPrompt.SetActive(false);
        interactionText.SetActive(false);
        dialogueBackground.SetActive(false);
        reputationThreshold = 20;
        

    }
    private void Update()
    {
        if(playerDetection && !isDialogueActive)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                OpenDialogue();
            }
        }


        //Disable movement once dialogue is active
        isDialogueActive = isDialogueActive = DialogSystem.Runtime.Core.DialogManager.Instance.IsConversationActive();
      /*  if (isDialogueActive)
        { 
            Cursor.visible = true;
            playerMovement.enabled = false;
            firstPersonLook.enabled = false;

            
        }
        else
        { 
            Cursor.visible = false;
            playerMovement.enabled = true;
            firstPersonLook.enabled =  true;

           
        }*/

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.name == "Player")
        { 
            playerDetection = true;
            interactionPrompt.SetActive(true);
            interactionText.SetActive(true);
            target = this.gameObject.transform.parent.name;
        }
    }

    private void OnTriggerExit(Collider other)
        {
            if(other.name == "Player")
            {
                playerDetection = false;
                interactionPrompt.SetActive(false);
                interactionText.SetActive(false);
            }
    }

    private void OpenDialogue()
    {
        
        interactionPrompt.SetActive(false);
        interactionText.SetActive(false);
        Debug.Log(target);
        
        //Find NPC name
        /* Test = NPC name */
        if (reputationManager.reputation >= reputationThreshold)
        {
            Debug.Log(target + "_Meeting dialog triggered!");
            DialogSystem.Runtime.Core.DialogManager.Instance.PlayDialogByID(target + "_Meeting", () => Debug.Log("Dialog finished!"));
            

        }
        else
        {
            Debug.Log("Low reputation dialog triggered!");
            DialogSystem.Runtime.Core.DialogManager.Instance.PlayDialogByID(target + "_LowRep", () => Debug.Log("Dialog finished!"));

        }

    }
}