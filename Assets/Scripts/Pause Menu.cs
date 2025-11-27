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

    public static bool isGamePaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isGamePaused = false;
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        title.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TriggerPause();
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

    }

    public void ResumeGame()
    {
        resumeButton.SetActive(false);
        settingsButton.SetActive(false);
        menuButton.SetActive(false);
        title.SetActive(false);
        isGamePaused = false;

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