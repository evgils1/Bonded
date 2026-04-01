using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueController : MonoBehaviour
{
    public static DialogueController Instance { get; private set; }

    public GameObject dialoguePanel;
    public TMP_Text dialogueText, nameText, dialogueContinue;
    public Transform choiceContainer;
    public GameObject choiceButtonPrefab;

    public PlayerMovement playerMovement;
    public FirstPersonLook playerLook;
    public Jump jump;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject); //only want one
        Debug.Log("Dialogue insance: " + Instance);
    }

    public void ShowDialogueUI(bool show)
    {
        dialoguePanel.SetActive(show);
        dialogueText.gameObject.SetActive(show);
       // dialogueContinue.gameObject.SetActive(show);
        Cursor.visible = show;
        playerMovement.enabled = !show;
        playerLook.enabled = !show;
        jump.enabled = !show;
        if (show == true) Cursor.lockState = CursorLockMode.None;
        else Cursor.lockState = CursorLockMode.Locked;
    }

    public void SetNPCInfo(string npcName)
    {
        nameText.text = npcName;
    }

    public void SetDialogueText(string text)
    {
        dialogueText.text = text;
    }

    public void ClearChoices()
    {
        foreach (Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }
    }

    public void CreateChoiceButton(string choiceText, UnityEngine.Events.UnityAction onClick)
    {
        GameObject choiceButton = Instantiate(choiceButtonPrefab, choiceContainer);
        choiceButton.GetComponentInChildren<TMP_Text>().text = choiceText;
        choiceButton.GetComponent<Button>().onClick.AddListener(onClick);
    }
}
