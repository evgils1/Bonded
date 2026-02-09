using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    [Header("Repuation UI")]
    [SerializeField] private Slider reputationBar;
    [SerializeField] ReputationManager reputationManager;

    private void Start()
    {
        if(reputationBar == null)
        {
            Debug.LogError("Reputation bar is not assigned in the inspector.");
        }
        if(reputationManager == null)
        {
            Debug.LogError("Reputation manager is not assigned in the inspector.");
        }
    }

    private void Update()
    {
        Reputation();
    }

    private void Reputation()
    {
        reputationBar.value = reputationManager.reputation;
    }
}
