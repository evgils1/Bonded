using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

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

    private void Start()
    {
        voice = GetComponent<AudioSource>();
        interactionPrompt.SetActive(false);
        interactionText.SetActive(false);
        dialogueBackground.SetActive(false);

    }
    private void Update()
    {
        if(playerDetection && !isDialogueActive)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Interacting with NPC");
                OpenDialogue();
            }
        }
        if(playerDetection && isDialogueActive)
        {
            NextLine();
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
        PauseMenu.isGamePaused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        //disable player movement & player look & unlock cursor
        //enable dialogue UI
        dialogueBackground.SetActive(true);

        interactionPrompt.SetActive(false);
        interactionText.SetActive(false);

        isDialogueActive = true;
        dialogueIndex = 0;

        nameText.text = dialogueData.npcName;
        //pause movement
        StartCoroutine(TypeLine());

    }

    private void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.text = dialogueData.dialogueLines[dialogueIndex];
            isTyping = false;
        }
        else if (dialogueIndex + 1 < dialogueData.dialogueLines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else
        {
            CloseDialogue();
        }
    }
    public void CloseDialogue()
    {
        PauseMenu.isGamePaused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        //enable player movement & player look & lock cursor
        //disable dialogue UI
        dialogueBackground.SetActive(false);


        StopAllCoroutines();
        isDialogueActive = false;
        dialogueText.text = " ";
        dialoguePanel.SetActive(false);
        //unpause game
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueText.SetText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            voice.Play();
            dialogueText.text = dialogueText.text + letter;
            Debug.Log("Typing line: " + dialogueData.dialogueLines[dialogueIndex]);
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            
        }

        isTyping = false;
        if(dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            voice.Play();
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }
}
