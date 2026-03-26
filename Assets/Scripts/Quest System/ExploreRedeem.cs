using UnityEngine;

public class ExploreRedeem : MonoBehaviour
{
    public QuestUI questUI;
    //when collider is triggered by player, if explore quest is active, then redeem the corresponding task and update the quest log
    private void OnTriggerEnter(Collider other)
    {
      
        if (other.name == "Player")
        {
            QuestController.Instance.MarkLocationExplored(this.name);
        }

    }
}
