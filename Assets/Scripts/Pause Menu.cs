using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject resumeButton;
    [SerializeField]
    private GameObject settingsButton;
    [SerializeField]
    private GameObject menuButton;
    [SerializeField]
    private GameObject title;
    [SerializeField]
    private GameObject background;

    public static bool isGamePaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isGamePaused = false;
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        title.SetActive(false);
        background.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && isGamePaused == false)
        {
            TriggerPause();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isGamePaused == true)
        {
            ResumeGame();
        }
    }
    public void TriggerPause()
    {
        isGamePaused = true;
        Debug.Log("Pause Menu");
        resumeButton.SetActive(true);
        settingsButton.SetActive(true);
        menuButton.SetActive(true);
        title.SetActive(true);
        background.SetActive(true);

    }

    public void ResumeGame()
    {
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        title.SetActive(false);
        isGamePaused = false;
        background.SetActive(false);

    }

    public void MainMenu()
    {
        //should add a Save and quit pop up?
        SceneManager.LoadScene("Main Menu");
    }

    public bool PauseCheck()
    {
        return isGamePaused;
    }
}