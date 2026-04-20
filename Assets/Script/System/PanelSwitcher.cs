using UnityEngine;
using DG.Tweening;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PanelManager : MonoBehaviour
{
    public static PanelManager Instance;

    [HideInInspector]
    public bool hasReturnedFromPanel = false;

    [Header("Main Menu")]
    public GameObject mainMenuPanel;
    public CanvasGroup mainMenuCanvasGroup;
    public DropOrUp[] menuButtons;

    [Header("Profile Panel")]
    public GameObject profilePanel;
    public ScrollRect profileScrollRect;
    public BorderSwitcher profileBorderSwitcher;

    [Header("Panel Utama Materi")]
    public GameObject panelUtamaMateri;
    public MateriPanelAnimator materiAnimator;

    [Header("Materi Buttons")]
    public GameObject materi1;
    public GameObject materi2;
    public GameObject materi3;

    [Header("Spawner")]
    public CharacterSpawner characterSpawner;
    public MenuAnimation menuAnimation;

    [Header("Panel Detektif")]
    public GameObject detektifPanel;
    public ScrollRect detektifScrollRect;
    public BorderSwitcher detektifBorderSwitcher;

    [Header("Panel Evaluasi")]
    public GameObject evaluasiPanel;
    public ScrollRect evaluasiScrollRect;
    public BorderSwitcher evaluasiBorderSwitcher;

    [Header("Panel Refleksi")]
    public GameObject refleksiPanel;
    public ScrollRect refleksiScrollRect;
    public BorderSwitcher refleksiBorderSwitcher;

    void Start()
    {
        if (menuButtons.Length == 0)
            Debug.LogError("Belum ada tombol yang diassign ke menuButtons!");
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    // === DETEKTIF ===
    public void OpenDetektifPanel()
    {
        OpenPanel(detektifPanel, detektifScrollRect, detektifBorderSwitcher);
    }

    public void BackFromDetektifPanel()
    {
        hasReturnedFromPanel = true;
        ClosePanel(detektifPanel);
    }

    // === PROFILE ===
    public void OpenProfile()
    {
        OpenPanel(profilePanel, profileScrollRect, profileBorderSwitcher);
    }

    public void BackFromProfile()
    {
        hasReturnedFromPanel = true;
        ClosePanel(profilePanel);
    }

    // === EVALUASI ===
    public void OpenEvaluasiPanel()
    {
        OpenPanel(evaluasiPanel, evaluasiScrollRect, evaluasiBorderSwitcher);
    }

    public void BackFromEvaluasiPanel()
    {
        hasReturnedFromPanel = true;
        ClosePanel(evaluasiPanel);
    }

    // === REFLEKSI ===
    public void OpenRefleksiPanel()
    {
        OpenPanel(refleksiPanel, refleksiScrollRect, refleksiBorderSwitcher);
    }

    public void BackFromRefleksiPanel()
    {
        hasReturnedFromPanel = true;
        ClosePanel(refleksiPanel);
    }

    // === CORE PANEL METHODS ===
    private void FadePanel(CanvasGroup cg, bool fadeIn, float duration = 0.5f)
    {
        cg.interactable = fadeIn;
        cg.blocksRaycasts = fadeIn;
        cg.DOFade(fadeIn ? 1 : 0, duration);
    }

    private void OpenPanel(GameObject panel, ScrollRect scrollRect, BorderSwitcher borderSwitcher)
    {
        panel.SetActive(true);
        StartCoroutine(ResetScroll(scrollRect));

        panel.transform.localScale = Vector3.zero;
        panel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);

        FadePanel(mainMenuCanvasGroup, false);

        if (borderSwitcher != null)
            borderSwitcher.ResetToFirstBorder();
    }

    private void ClosePanel(GameObject panel)
    {
        panel.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                panel.SetActive(false);

                FadePanel(mainMenuCanvasGroup, true);
                mainMenuPanel.transform.localScale = Vector3.zero;
                mainMenuPanel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);

                if (menuAnimation != null)
                    menuAnimation.CloseMenuInstant();

                PlayMainMenuAnimation();
            });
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

    public void PlayMainMenuAnimation()
    {
        // Isi sesuai animasi main menu jika ada
    }

    // === PANEL MATERI ===
    public void OpenPanelUtamaMateri()
    {
        Debug.Log(">> Membuka panel materi...");
        panelUtamaMateri.SetActive(true);
        Debug.Log(">> Reset posisi semua elemen materi");
        materiAnimator.SetSemuaKePosisiAwal();

        FadePanel(mainMenuCanvasGroup, false);
        StartCoroutine(PlayMateriAnimWithDelay());
        panelUtamaMateri.transform.localScale = Vector3.one;
    }

    private IEnumerator PlayMateriAnimWithDelay()
    {
        yield return new WaitForEndOfFrame();
        yield return StartCoroutine(materiAnimator.MulaiAnimasi());
    }

    public void BackFromPanelUtamaMateri()
    {
        panelUtamaMateri.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                panelUtamaMateri.SetActive(false);

                FadePanel(mainMenuCanvasGroup, true);
                mainMenuPanel.transform.localScale = Vector3.zero;
                mainMenuPanel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);

                StartCoroutine(DelayResetMateriPanel());

                if (menuAnimation != null)
                    menuAnimation.CloseMenuInstant();

                PlayMainMenuAnimation();
            });
    }

    private IEnumerator DelayResetMateriPanel()
    {
        yield return null;
        materiAnimator.SetSemuaKePosisiAwal();
    }

    // === MINI GAME ===
    public void GoToMiniGameScene(string sceneName)
    {
        float delayBetween = 0.1f;
        float duration = 0.5f;
        float moveDistance = 900f;

        Sequence seq = DOTween.Sequence();

        for (int i = 0; i < menuButtons.Length; i++)
        {
            RectTransform btnTransform = menuButtons[i].GetComponent<RectTransform>();
            if (btnTransform != null)
            {
                seq.Insert(i * delayBetween, btnTransform.DOAnchorPosY(btnTransform.anchoredPosition.y + moveDistance, duration).SetEase(Ease.InBack));
            }
        }

        seq.OnComplete(() =>
        {
            LoadingData.sceneToLoad = sceneName;
            SceneManager.LoadScene("LoadingScene");
        });
    }
}
