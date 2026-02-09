using UnityEngine;

public class ReputationManager : MonoBehaviour
{
    [HideInInspector]
    public float max = 100;
    [HideInInspector]
    public float min = 0;

    [HideInInspector]
    public float reputation;
    [HideInInspector]
    public float reputationChangeRate;

    private void Start()
    {
        reputationChangeRate = 5;
        reputation = 15;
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
        reputation = reputation - amount;
        if (reputation < min)
        {
            reputation = min;
        }
        Debug.Log("Reputation decreased. Current reputation: " + reputation);
    }

    public void IncreaseReputation(float amount)
    {
        Debug.Log("Increasing reputation by: " + reputationChangeRate);
        reputation = reputation + amount;
        if (reputation > max)
        {
            reputation = max;
        }
        Debug.Log("Reputation increased. Current reputation: " + reputation);
    }

    //Add Save Data and Load Data functions here
}
