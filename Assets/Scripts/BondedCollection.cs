using UnityEngine;

public class BondedCollection : MonoBehaviour
{
    //when collider triggered!
    //if player does not have key in inv run some dialogue
    //if player has key move cat object to outside cage
    //quest objective 'rescue' complete
    //activate quest 'get home'

    //key id = 3

    private bool hasKey;
    public Quest rescueQuest;
    public Quest getHomeQuest;
    public GameObject cat;
    public Vector3 unlockLocation;
    public Quaternion rotation;
    public GameObject interaction;
    public NPC catDialogue;
    public NPC noKeyDialogue;
    public bool catMoved;
    
    private bool unlock;
    private bool colliderTriggered;

    private void OnTriggerEnter(Collider other)
    {
        if (other.name == "Player")
        {
            colliderTriggered = true;
            hasKey = InventoryController.Instance.HasItem(3);
            interaction.SetActive(true);
            if (hasKey)
            {
                unlock = true;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.name == "Player")
        {
            colliderTriggered = false;
            interaction.SetActive(false);
        }
    }
    private void Update()
    {
        if (colliderTriggered)
        {
            if (unlock)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    QuestController.Instance.CheckInventoryForQuests();
                    UseKey();
                }
            }
            if (!hasKey)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    noKeyDialogue.StartDialogue();
                }
            }
     
        }
    }

    public void UseKey()
    {
        QuestController.Instance.CompletedCustomObjective(rescueQuest);
        MoveCat();
    }
    public void MoveCat()
    {
        cat.transform.position = unlockLocation; 
        cat.transform.rotation = rotation;
        catMoved = true;
        this.GetComponent<BondedCollection>().enabled = false; //disable this script so it can't be triggered again
    }

}
