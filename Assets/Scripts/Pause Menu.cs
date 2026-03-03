using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject pauseMenu;
    

    public static bool isGamePaused;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pauseMenu.SetActive(false);
    }
    private void Update()
    {
       // Debug.Log(isGamePaused);
        if (Input.GetKeyDown(KeyCode.Escape) && isGamePaused == false)
        {
            isGamePaused = true;
            TriggerPause();
        }
        else if (Input.GetKeyDown(KeyCode.Escape) && isGamePaused == true)
        {
            Debug.Log("Game unpaused through esc");
            ResumeGame();
        }
    }
    public void TriggerPause()
    {

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        pauseMenu.SetActive(true);
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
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