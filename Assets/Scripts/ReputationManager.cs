using UnityEngine;

public class ReputationManager : MonoBehaviour
{
    [HideInInspector]
    public int max;
    [HideInInspector]
    public int min;

    [HideInInspector]
    public int reputation;
    [HideInInspector]
    public int reputationChangeRate;

    public int currentReputation;

    private void Start()
    {
        reputationChangeRate = 5;
        reputation = 15;
        max = 100;
        min = 0;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("Current reputation: " + reputation);
        }
    }

    public void DecreaseReputation(int amount)
    {
        currentReputation = reputation;
        reputation = currentReputation - amount;
        if (reputation < min)
        {
            reputation = min;
        }
        Debug.Log("Reputation decreased. Current reputation: " + reputation);
        QuestController.Instance.CheckReputationForQuests();
    }

    public void IncreaseReputation(int amount)
    {
        currentReputation = reputation;
        reputation = currentReputation + amount;
        if (reputation > max)
        {
            reputation = max;
        }
        Debug.Log("Reputation increased. Current reputation: " + reputation);
        QuestController.Instance.CheckReputationForQuests();
    }
}
