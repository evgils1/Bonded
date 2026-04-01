using UnityEngine;

public class StartMenu : MonoBehaviour
{
    public GameObject startMenuUI;

    public PlayerMovement playerMovement;
    public FirstPersonLook playerLook;
    public PauseMenu pauseMenu;
    void Start()
    {
        startMenuUI.SetActive(true);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseUI();
        }
    }
    public void CloseUI()
    {
        startMenuUI.SetActive(false);
    }
}
