using UnityEngine;
using UnityEngine.UI;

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
    public Slider reputationSlider;

    private void Start()
    {
        reputationChangeRate = 5;
        max = 100;
        min = 0;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("Current reputation: " + reputation);
        }
        SetReputation();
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

    public void SetReputation()
    {
        reputationSlider.value = reputation;
    }
}
