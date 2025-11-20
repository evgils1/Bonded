using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Level1a"); // Opens Game Scene
    }

    public void Settings()
    {
        Debug.Log("Settings Pressed");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}