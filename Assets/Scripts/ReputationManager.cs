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

    private float currentReputation;

    private void Start()
    {
        reputationChangeRate = 5;
        reputation = 15;
        max = 100;
        min = 0;
    }

    private void Update()
    {
        // For testing purposes, you can use the following code to increase or decrease reputation with keyboard input.
        // Remove or comment out this code in production.
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            IncreaseReputation(reputationChangeRate);
        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            DecreaseReputation(reputationChangeRate);
            
        }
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
        Debug.Log("Current reputation before increase: " + currentReputation + ", reputation value: " + reputation);
        reputation = currentReputation + amount;
        if (reputation > max)
        {
            reputation = max;
        }
        Debug.Log("Reputation increased. Current reputation: " + reputation);
    }

    //Add Save Data and Load Data functions here
}
