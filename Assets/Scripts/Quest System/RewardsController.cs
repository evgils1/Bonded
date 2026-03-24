using UnityEngine;

public class RewardsController : MonoBehaviour
{
    public static RewardsController Instance { get; private set;  }

    private void Awake()
    {
        if(Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void GiveQuestRewards(Quest quest)
    {
        Debug.Log("Giving quest rewards!");
        if(quest?.rewards == null) return;

        foreach (var reward in quest.rewards)
        {
            switch (reward.type)
            {
                case RewardType.Item:
                    GiveItemReward(reward.rewardID, reward.amount);
                    break;
                case RewardType.Reputation:
                    GiveRepReward(reward.amount);
                    break;
            }
        }
    }

    public void GiveRepReward(int amount)
    {
        ReputationManager reputation = FindAnyObjectByType<ReputationManager>();
        reputation.IncreaseReputation(amount);
    }
    public void GiveItemReward(int itemID, int amount)
    {
        var itemPrefab = FindAnyObjectByType<ItemDictionary>()?.GetItemPrefab(itemID);

        if(itemPrefab == null)  return;

        for (int i = 0; i < amount; i++)
        {
            InventoryController.Instance.AddItem(itemPrefab);
            //doesn't consider a full inventory
        }
    }
}
