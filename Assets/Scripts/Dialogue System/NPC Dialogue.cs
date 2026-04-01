using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "Dialogue System/NPC Dialogue")]

public class NPCDialogue : ScriptableObject
{
    public string npcName;
    //public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] autoProgressLines;
    public bool[] endDialogueLines; //where dialogue ends
    public float autoProgressDelay = 0.5f;
    public float typingSpeed = 0.05f;
    public AudioClip voiceSound;
    public float voicePitch = 1f;

    public DialogueChoice[] dialogueChoices;

    public int lowRepIndex;
    public int highRepIndex;
    public int questInProgressIndex; //what is said while quest is in progress
    public int questCompletedIndex; //what is said when quest is completed
    public Quest quest; //quest NPC gives

    public int reputationThreshold; //reputation needed for dialogue to change
}


[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex; //line where choices appear
    public string[] choices; //text for each choice
    public int[] nextDialogueIndexes; //where to go for each choice
    public bool[] givesQuest;
}
