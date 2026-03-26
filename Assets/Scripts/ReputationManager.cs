using UnityEngine;

public class ReputationManager : MonoBehaviour
{
    [HideInInspector]
    public float max;
    [HideInInspector]
    public float min;

    [HideInInspector]
    public float reputation;
    [HideInInspector]
    public float reputationChangeRate;

    public float currentReputation;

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

    public void DecreaseReputation(float amount)
    {
        currentReputation = reputation;
        reputation = currentReputation - amount;
        if (reputation < min)
        {
            reputation = min;
        }
        Debug.Log("Reputation decreased. Current reputation: " + reputation);
    }

    public void IncreaseReputation(float amount)
    {
        currentReputation = reputation;
        reputation = currentReputation + amount;
        if (reputation > max)
        {
            reputation = max;
        }
        Debug.Log("Reputation increased. Current reputation: " + reputation);
    }

    //Add Save Data and Load Data functions here
}
