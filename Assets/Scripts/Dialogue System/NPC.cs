using TMPro;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public NPCDialogue dialogueData;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    //public Image npcPortrait;

    private int dialogueIndex;
    private bool isTyping, isDialogueActive;

    /*caninteract method:
     *      return !isDialogueActive;
     * interact method:
     *  if (dialogeData == null || gamepaused && !isDialogueActive) return;
     *  
     *  if(isDialogueActive)
     *  {
     *      NextLine();
     *  }
     *  else
     *  {
     *      StartDialogue();
     *  }
     *  
     *  start dialogue method:
     *      isDialogueActive = true;
     *      dialogueIndex = 0;
     *      
     *      nameText.setText(dialogueData.npcName);
     *      
     *      dialoguePanel.SetActive(true);
     *      pausegame
     *      
     *      StartCoroutine(TypeLine());
     *      
     * next line method:
     *      if(isTyping){
     *          StopAllCoroutines();
     *          dialogueText.text = dialogueData.dialogueLines[dialogueIndex];
     *          isTyping = false;
     *      }
     *      else if(dialogueIndex + 1 < dialogueData.dialogueLines.length)
     *      {
     *          StartCoroutine(TypeLine());
     *      }
     *      else{
     *          EndDialogue();  
     *      }
     *          
*      COROUTINE TypeLine(){
    *      IEnumerator TypeLine(){
    *      istypeing = true;
    *      dialogueText.text = "";
    *      
    *      foreach(char letter in dialogueData.dialogueLines[dialogueIndex]){
        *      dialogueText.text += letter;
        *      yield return new WaitForSeconds(dialogueData.typingSpeed);
    *      }
    *      
        *      istypeing = false;
        *      if(dialogueData.autoProgressLines.length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        *      {
        *          yield return new WaitForSeconds(dialogueData.autoProgressDelay);
        *          NextLine();
        *       }
     *          
     *End Dialogue method:
     *  StopAllCoroutines();
     *  isDialogueActive = false;
     *  dialogueText.text = "";
     *  dialoguePanel.SetActive(false);
     *  unpause game
     *  */
}
