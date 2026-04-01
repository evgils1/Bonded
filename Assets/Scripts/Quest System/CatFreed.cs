using UnityEngine;

public class CatFreed : MonoBehaviour
{
    private BondedCollection bondedCollection;
    private GameObject cat;
    private GameObject player;
    private DialogueSystem dialogueSystem;
    void Start()
    {
        cat = this.gameObject;
        player = FindObjectOfType<ReputationManager>().gameObject; // Assuming the player has the ReputationManager script attached
        bondedCollection = FindObjectOfType<BondedCollection>();
        dialogueSystem = GetComponentInChildren<DialogueSystem>();
    }

    // Update is called once per frame
    void Update()
    {
        if (bondedCollection.catMoved)
        {
           dialogueSystem.enabled = true;
        }

    }
    public void Follow()
    {
        //make cat child of player
        cat.transform.SetParent(player.transform);
    }
}
