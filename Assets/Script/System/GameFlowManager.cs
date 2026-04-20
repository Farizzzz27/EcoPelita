using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject panelMenu;
    public GameObject panelPetunjuk;
    public GameObject panelSoal;
    public GameObject panelWin;

    [Header("Win Manager")]
    public WinManager winManager;  // drag dari inspector

    void Start()
    {
        ShowPanel(panelMenu);
    }

    void ShowPanel(GameObject panel)
    {
        panelMenu.SetActive(false);
        panelPetunjuk.SetActive(false);
        panelSoal.SetActive(false);
        panelWin.SetActive(false);

        if (panel != null)
            panel.SetActive(true);
    }

    public void StartGame()
    {
        ShowPanel(panelPetunjuk);
    }

    public void MulaiSoal()
    {
        ShowPanel(panelSoal);
    }

    public void FinishSoal(int score)
    {
        ShowPanel(panelWin);

        if (winManager != null)
            winManager.ShowWin(score); // kasih score ke WinManager
    }
}
