using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button loadButton;
    public GameObject loadShadow;
    public GameObject settingsPage;

    //disable load game if no SaveData.Json exists.
    private string saveFile;

    public void Awake()
    {
        saveFile = Application.persistentDataPath+ @"\saveData.json";
        bool exists = File.Exists(saveFile);
        if (!exists)
        {
           loadButton.gameObject.SetActive(false);
            loadShadow.SetActive(false);    
            
        }
        settingsPage.SetActive(false);

    }
    public void Settings()
    {
        settingsPage.SetActive(true);
    }

    public void CloseSettings()
    {
        settingsPage.SetActive(false);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void OpenWeb()
    {
        Application.OpenURL("https://forms.gle/odVByVZKM8T4KEv2A");
    }
}