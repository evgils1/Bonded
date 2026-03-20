using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AsyncLoader : MonoBehaviour
{
    [SerializeField] private GameObject loadingScreen, mainMenu;
    [SerializeField] private Slider loadingBar;


    public void LoadLevelBtn(string level)
    {
        mainMenu.SetActive(false);
        loadingScreen.SetActive(true);

        //run the async
        StartCoroutine(LoadLevelASync(level));
    }

    IEnumerator LoadLevelASync(string level)
    {
        AsyncOperation load = SceneManager.LoadSceneAsync(level);

        while (!load.isDone) {
            float progressValue = Mathf.Clamp01(load.progress / 0.9f);
            loadingBar.value = progressValue;
            yield return null;
        }
    }
}
