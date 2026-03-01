using UnityEngine;

public class QuestMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject questMenu;

    public void OpenQuest()
    {
        questMenu.SetActive(true);
    }
    public void CloseQuest()
    {
        questMenu.SetActive(false);
    }

}
