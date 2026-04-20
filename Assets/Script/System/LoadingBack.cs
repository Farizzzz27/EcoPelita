using UnityEngine.SceneManagement;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    [Header("Nama Scene Tujuan")]
    [SerializeField] private string targetSceneName = "MainMenu";

    public void GoBackToMainMenu()
    {
        LoadingData.sceneToLoad = targetSceneName;

        // Pindah ke LoadingScene
        SceneManager.LoadScene("LoadingScene");
    }
}
