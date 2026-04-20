using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public GameObject loadingPanel;
    public Text loadingText;
    public Image loadingBar;

    private float currentProgress = 0f;

    void Start()
    {
        loadingPanel.SetActive(true);
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(LoadingData.sceneToLoad);
        asyncLoad.allowSceneActivation = false;

        while (currentProgress < 1f)
        {
            // Target progress berdasarkan async progress
            float targetProgress = Mathf.Clamp01(asyncLoad.progress / 0.9f);

            // Lerp untuk transisi smooth
            currentProgress = Mathf.MoveTowards(currentProgress, targetProgress, Time.deltaTime * 0.5f);

            loadingBar.fillAmount = currentProgress;
            loadingText.text = "Loading... " + (int)(currentProgress * 100f) + "%";

            yield return null;
        }

        yield return new WaitForSeconds(0.5f); // Biar keliatan penuh dulu
        loadingBar.fillAmount = 1f;
        loadingText.text = "Loading... 100%";

        asyncLoad.allowSceneActivation = true;
    }
}
