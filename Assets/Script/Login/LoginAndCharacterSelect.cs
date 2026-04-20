using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Collections;

public class LoginAndCharacterSelectSimple : MonoBehaviour
{
    [Header("Login Panel")]
    public GameObject loginPanel;
    public InputField nameInput;
    public Button loginButton;

    [Header("Character Select Panel")]
    public GameObject characterSelectPanel;
    public Button boyButton;
    public Button girlButton;

    [Header("Intro Panels")]
    public RectTransform panelAwalan;      // papan turun
    public RectTransform panelPetunjuk;    // panel petunjuk dengan border
    public float animDuration = 0.8f;
    public float waitBeforeUp = 1.5f;
    public float waitBeforeNext = 0.5f;

    [Header("Petunjuk Navigasi")]
    public Button panahKiri;
    public Button panahKanan;
    public GameObject[] borders; // Border1, Border2, Border3, dst.
    public Button lanjutButton; // tombol lanjut ke panel login

    [Header("Intro Loading")]
    public GameObject borderLoad;  // ⬅️ ini parent BorderLoad (background loading)
    public Image fillBar;           // isi loading bar (Fill)
    public float loadingDuration = 2f; // durasi loading sebelum panelAwalan mulai

    private int currentBorder = 0;

    private void Start()
    {
        // Panel setup awal
        loginPanel.SetActive(false);
        characterSelectPanel.SetActive(false);
        panelPetunjuk.gameObject.SetActive(false);
        panelAwalan.gameObject.SetActive(false);
        if (borderLoad != null) borderLoad.SetActive(false);

        if (lanjutButton != null) lanjutButton.gameObject.SetActive(false);
        if (panahKiri != null) panahKiri.gameObject.SetActive(false);
        if (panahKanan != null) panahKanan.gameObject.SetActive(false);

        // Event tombol
        loginButton.onClick.AddListener(OnLoginButtonClicked);
        boyButton.onClick.AddListener(() => OnCharacterSelected("Boy"));
        girlButton.onClick.AddListener(() => OnCharacterSelected("Girl"));

        if (panahKiri != null) panahKiri.onClick.AddListener(OnPrevBorder);
        if (panahKanan != null) panahKanan.onClick.AddListener(OnNextBorder);
        if (lanjutButton != null) lanjutButton.onClick.AddListener(OnFinishPetunjuk);

        // mulai dari intro loading
        StartCoroutine(StartLoadingThenIntro());
    }

    private IEnumerator StartLoadingThenIntro()
    {
        // pastikan panel lain nonaktif
        panelAwalan.gameObject.SetActive(false);
        panelPetunjuk.gameObject.SetActive(false);
        loginPanel.SetActive(false);
        characterSelectPanel.SetActive(false);

        // tampilkan border loading
        if (borderLoad != null)
            borderLoad.SetActive(true);

        // reset fill bar
        if (fillBar != null)
        {
            fillBar.fillAmount = 0f;
            // animasi isi bar penuh
            fillBar.DOFillAmount(1f, loadingDuration).SetEase(Ease.Linear);
        }

        // tunggu loading selesai
        yield return new WaitForSeconds(loadingDuration);

        // sembunyikan border loading setelah selesai
        if (borderLoad != null)
        {
            borderLoad.transform.DOScale(0f, 0.4f).SetEase(Ease.InBack).OnComplete(() =>
            {
                borderLoad.SetActive(false);
            });
        }

        // jalankan animasi panelAwalan
        yield return new WaitForSeconds(0.4f);
        StartCoroutine(StartIntroSequence());
    }

    private IEnumerator StartIntroSequence()
    {
        panelAwalan.gameObject.SetActive(true);

        // Awal posisi panel awalan di atas
        Vector2 startPos = panelAwalan.anchoredPosition;
        panelAwalan.anchoredPosition = new Vector2(startPos.x, startPos.y + 800);

        // Turun
        panelAwalan.DOAnchorPosY(startPos.y, animDuration).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(animDuration + waitBeforeUp);

        // Naik lagi
        panelAwalan.DOAnchorPosY(startPos.y + 800, animDuration).SetEase(Ease.InBack);
        yield return new WaitForSeconds(animDuration + waitBeforeNext);

        // Munculkan panel petunjuk
        panelPetunjuk.gameObject.SetActive(true);
        currentBorder = 0;
        ShowBorder(currentBorder);
    }

    private void ShowBorder(int index)
    {
        if (borders == null || borders.Length == 0) return;
        if (index < 0) index = 0;
        if (index >= borders.Length) index = borders.Length - 1;
        currentBorder = index;

        for (int i = 0; i < borders.Length; i++)
        {
            if (borders[i] != null)
                borders[i].SetActive(i == index);
        }

        bool isFirst = (index == 0);
        bool isLast = (index == borders.Length - 1);

        if (panahKiri != null)
            panahKiri.gameObject.SetActive(!isFirst);

        if (panahKanan != null)
            panahKanan.gameObject.SetActive(!isLast);

        if (borders.Length == 1)
        {
            if (panahKiri != null) panahKiri.gameObject.SetActive(false);
            if (panahKanan != null) panahKanan.gameObject.SetActive(false);
        }

        if (lanjutButton != null)
        {
            if (isLast)
            {
                if (!lanjutButton.gameObject.activeSelf)
                {
                    lanjutButton.gameObject.SetActive(true);
                    lanjutButton.transform.localScale = Vector3.zero;
                    lanjutButton.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
                }
            }
            else
            {
                lanjutButton.gameObject.SetActive(false);
            }
        }
    }

    private void OnPrevBorder()
    {
        if (borders == null || borders.Length == 0) return;
        currentBorder = Mathf.Max(0, currentBorder - 1);
        ShowBorder(currentBorder);
    }

    private void OnNextBorder()
    {
        if (borders == null || borders.Length == 0) return;
        currentBorder = Mathf.Min(borders.Length - 1, currentBorder + 1);
        ShowBorder(currentBorder);
    }

    public void OnFinishPetunjuk()
    {
        panelPetunjuk.gameObject.SetActive(false);
        loginPanel.SetActive(true);
    }

    private void OnLoginButtonClicked()
    {
        if (string.IsNullOrEmpty(nameInput.text))
        {
            Debug.LogWarning("Nama belum diisi!");
            return;
        }

        PlayerPrefs.SetString("PlayerName", nameInput.text);

        loginPanel.SetActive(false);
        characterSelectPanel.SetActive(true);
    }

    private void OnCharacterSelected(string character)
    {
        Debug.Log("Character selected: " + character);
        PlayerPrefs.SetString("SelectedCharacter", character);
        SceneManager.LoadScene("MainMenu");
    }
}
