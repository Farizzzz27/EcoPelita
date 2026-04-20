using UnityEngine;
using DG.Tweening;
using System.Collections;
using UnityEngine.UI;

public class MateriPanelManager : MonoBehaviour
{
    [Header("Main Panel")]
    public GameObject panelUtamaMateri;

    [Header("Main Buttons and Title")]
    public GameObject judul;
    public GameObject back;
    public GameObject tujuan;
    public GameObject materi1;
    public GameObject materi2;
    public GameObject materi3;
    public GameObject iceBreakingButton;
    public GameObject misiButton; 
    public GameObject kipasButton;

    [Header("Materi Panels")]
    public GameObject materi1Panel;
    public GameObject materi2Panel;
    public GameObject materi3Panel;

    public ScrollRect scrollRect1;
    public ScrollRect scrollRect2;
    public ScrollRect scrollRect3;

    public BorderSwitcher borderSwitcher1;
    public BorderSwitcher borderSwitcher2;
    public BorderSwitcher borderSwitcher3;
    public ScrollRect scrollRectIceBreaking;

    [Header("Panel Tambahan")]
    public GameObject panelTujuanPembelajaran;
    public GameObject panelIceBreaking;
    public GameObject panelMisi;   // ✅ Panel Misi
    // 🔥 Panel Kipas dihapus

    private GameObject currentActivePanel;
    public MenuAnimation menuAnimation;
    public GameObject panelIceBreakingInnerPanel;

    private bool isIceBreakingPlaying = false;

    void Start()
    {
        // Materi
        materi1Panel.SetActive(false);
        materi2Panel.SetActive(false);
        materi3Panel.SetActive(false);

        // Tambahan
        panelTujuanPembelajaran.SetActive(false);
        panelIceBreaking.SetActive(false);
        panelMisi.SetActive(false);   // ✅ Nonaktifkan saat start
        // 🔥 panelKipas dihapus

        currentActivePanel = null;
        isIceBreakingPlaying = false;

      
    }
   

    // ------------------ MATERI ------------------

    public void OpenMateri1()
    {
        SetMainButtons(false);
        currentActivePanel = materi1Panel;
        OpenPanel(materi1Panel, scrollRect1, borderSwitcher1);
    }

    public void OpenMateri2()
    {
        SetMainButtons(false);
        currentActivePanel = materi2Panel;
        OpenPanel(materi2Panel, scrollRect2, null); // ❌ tidak pakai border switcher
    }

    public void OpenMateri3()
    {
        SetMainButtons(false);
        currentActivePanel = materi3Panel;
        OpenPanel(materi3Panel, scrollRect3, borderSwitcher3);
    }

    // ------------------ TUJUAN ------------------

    public void OpenTujuanPembelajaran()
    {
        SetMainButtons(false);
        currentActivePanel = panelTujuanPembelajaran;
        OpenSimplePanel(panelTujuanPembelajaran);
    }

    // ------------------ ICE BREAKING ------------------

    public void OpenIceBreaking()
    {
        SetMainButtons(false);
        currentActivePanel = panelIceBreaking;

        if (panelIceBreakingInnerPanel != null)
            panelIceBreakingInnerPanel.SetActive(true);

        panelIceBreaking.SetActive(true);
        panelIceBreaking.transform.localScale = Vector3.zero;
        panelIceBreaking.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);

        StartCoroutine(ResetScroll(scrollRectIceBreaking));
    }

    // ------------------ PANEL MISI ------------------

    public void OpenMisi()
    {
        SetMainButtons(false);
        currentActivePanel = panelMisi;
        OpenSimplePanel(panelMisi);
    }

    // ------------------ BACK ------------------

    public void BackButton()
    {
        if (currentActivePanel != null)
        {
            if (currentActivePanel == panelIceBreaking && isIceBreakingPlaying)
            {
                if (panelIceBreakingInnerPanel != null)
                    panelIceBreakingInnerPanel.SetActive(true);

                MusicManager.Instance.StopIceBreakingSong();
                isIceBreakingPlaying = false;

                BackToPanelUtama(panelIceBreaking);
            }
            else
            {
                BackToPanelUtama(currentActivePanel);
            }
        }
    }

    public void PlayIceBreaking()
    {
        if (!isIceBreakingPlaying)
        {
            isIceBreakingPlaying = true;

            // Hide inner panel kalau perlu
            if (panelIceBreakingInnerPanel != null)
                panelIceBreakingInnerPanel.SetActive(false);

            MusicManager.Instance.PlayIceBreakingSong(() =>
            {
                // Callback setelah lagu selesai
                Debug.Log("Ice Breaking selesai!");
                isIceBreakingPlaying = false;

                // Kalau mau balik ke menu otomatis:
                if (panelIceBreaking != null)
                    BackToPanelUtama(panelIceBreaking);
            });
        }
    }


    public void StopIceBreakingAndReturnToMainMenu()
    {
        MusicManager.Instance.StopIceBreakingSong();
        isIceBreakingPlaying = false;

        if (panelIceBreakingInnerPanel != null)
            panelIceBreakingInnerPanel.SetActive(true);

        BackToPanelUtama(panelIceBreaking);
    }

    public void BackToPanelUtama(GameObject currentPanel)
    {
        currentPanel.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                currentPanel.SetActive(false);
                currentActivePanel = null;

                if (menuAnimation != null)
                    menuAnimation.CloseMenuInstant();

                panelUtamaMateri.SetActive(true);
                panelUtamaMateri.transform.localScale = Vector3.zero;

                SetMainButtons(true);

                panelUtamaMateri.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
            });
    }

    // ------------------ HELPER ------------------

    private void OpenPanel(GameObject panel, ScrollRect scrollRect, BorderSwitcher borderSwitcher)
    {
        panel.SetActive(true);
        if (scrollRect != null)
            StartCoroutine(ResetScroll(scrollRect));

        panel.transform.localScale = Vector3.zero;
        panel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);

        if (borderSwitcher != null)
            borderSwitcher.ResetToFirstBorder();
    }

    private void OpenSimplePanel(GameObject panel)
    {
        panel.SetActive(true);
        panel.transform.localScale = Vector3.zero;
        panel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);
    }

    private IEnumerator ResetScroll(ScrollRect scrollRect)
    {
        yield return new WaitForEndOfFrame();

        if (scrollRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollRect.content);
            yield return new WaitForEndOfFrame();

            scrollRect.verticalNormalizedPosition = 1f;
            scrollRect.content.anchoredPosition = Vector2.zero;
        }
    }

    private void SetMainButtons(bool state)
    {
        judul.SetActive(state);
        back.SetActive(state);
        tujuan.SetActive(state);
        materi1.SetActive(state);
        materi2.SetActive(state);
        materi3.SetActive(state);
        iceBreakingButton.SetActive(state);
        misiButton.SetActive(state);
        kipasButton.SetActive(state);
    }
}
