using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System.Collections;


public class IntroAnimator : MonoBehaviour
{
    [Header("UI Elements")]
    public RectTransform karakter;
    public RectTransform bubble;
    public Text bubbleText;

    [Header("Menu Buttons (Profile, Materi, LK, MiniGames, Evaluasi, Refleksi)")]
    public MenuButtonData[] menuButtons; // tiap tombol bisa atur target Y sendiri

    [Header("DropOrUp Components")]
    public DropOrUp title;
    public DropOrUp settingsButton;
    public DropOrUp Exit;
    public DropOrUp kananBawahButton;

    private void Start()
    {
        if (karakter != null)
            karakter.gameObject.SetActive(true);

        StartCoroutine(PlayIntroSequence());
    }

    private IEnumerator PlayIntroSequence()
    {
        // === STEP 1: Karakter Turun ===
        karakter.anchoredPosition = new Vector2(karakter.anchoredPosition.x, 900);
        karakter.DOAnchorPosY(0, 1f).SetEase(Ease.OutBack);
        yield return new WaitForSeconds(1f);

        // === STEP 2: Bubble Muncul ===
        bubble.localScale = Vector3.zero;
        bubble.gameObject.SetActive(true);
        bubble.DOScale(1f, 0.5f).SetEase(Ease.OutBack);
        bubbleText.text = "";

        yield return new WaitForSeconds(0.5f);

        string message = "Siap jadi Eco Guardian? Petualangan seru menjaga bumi dimulai di sini!";
        foreach (char c in message)
        {
            bubbleText.text += c;
            yield return new WaitForSeconds(0.03f);
        }

        yield return new WaitForSeconds(2f);

        bubble.DOScale(0f, 0.3f).SetEase(Ease.InBack)
            .OnComplete(() => bubble.gameObject.SetActive(false));

        // === STEP 3: Tombol Muncul Satu per Satu ===
        float delay = 0.4f;
        foreach (MenuButtonData buttonData in menuButtons)
        {
            if (buttonData.buttonObject != null)
            {
                RectTransform rect = buttonData.buttonObject.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, 900);
                rect.DOAnchorPosY(buttonData.targetY, 1f).SetEase(Ease.OutCubic);
                yield return new WaitForSeconds(delay);
            }
        }

        // === STEP 4: UI Lain Turun ===
        if (title != null)
            title.PlayTitleDrop(3f, Ease.OutExpo);

        if (settingsButton != null)
            settingsButton.PlayTitleDrop(4f, Ease.OutQuart);

        if (settingsButton != null)
            Exit.PlayTitleDrop(4f, Ease.OutQuart);

        yield return new WaitForSeconds(0.3f);

        if (kananBawahButton != null)
            kananBawahButton.PlayTitleDrop(3.5f, Ease.OutCubic);

        // === STEP 5: Panel Aktifkan ===
        PanelManager.Instance.PlayMainMenuAnimation();
    }

    [System.Serializable]
    public class MenuButtonData
    {
        public GameObject buttonObject;
        public float targetY;  // posisi Y akhir tiap tombol
    }
}
