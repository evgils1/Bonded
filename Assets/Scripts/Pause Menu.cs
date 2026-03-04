using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PauseMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject pauseMenu;
    [Header("Pages")]
    [SerializeField] private GameObject mapView;
    [SerializeField] private GameObject inventory;
    [SerializeField] private GameObject journal;
    [SerializeField] private GameObject settings;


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

    //Open each page
    public void OpenMapView()
    {
        mapView.SetActive(true);

    }
    public void OpenInventory()
    {
        inventory.SetActive(true);
    }
    public void OpenJournal() 
    {
        journal.SetActive(true);
    }
    public void OpenSettings()
    {
        settings.SetActive(true);
    }

    //close each page
    public void CloseMapView()
    {
        mapView.SetActive(false);
    }
    public void CloseInventory()
    {
        inventory.SetActive(false);
    }
    public void CloseJournal()
    {
        journal.SetActive(false);
    }
    public void CloseSettings()
    {
        settings.SetActive(false);
    }

    public bool PauseCheck()
    {
        return isGamePaused;
    }
}