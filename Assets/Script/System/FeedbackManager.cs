using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class FeedbackManager : MonoBehaviour
{
    public static FeedbackManager Instance;

    [Header("UI Panel Feedback")]
    public GameObject feedbackPanel;
    public RectTransform spinningLight;
    public Image characterHappy;
    public Image characterSad;

    [Header("Sprites per karakter (optional)")]
    public Sprite girlHappySprite;
    public Sprite girlSadSprite;
    public Sprite boyHappySprite;
    public Sprite boySadSprite;

    [Header("Durasi & spin")]
    public float feedbackDuration = 1.6f;
    public float spinDuration = 1.0f;

    // internal
    private Coroutine closeCoroutine;

    private void Awake()
    {
        Instance = this;
        if (feedbackPanel != null) feedbackPanel.SetActive(false);
        if (spinningLight != null) spinningLight.gameObject.SetActive(false);
        if (characterHappy != null) characterHappy.gameObject.SetActive(false);
        if (characterSad != null) characterSad.gameObject.SetActive(false);
    }

    /// <summary>
    /// Tampilkan feedback.
    /// playSfx: kalau false, tidak memutar SFX jawaban—berguna untuk soal terakhir.
    /// onComplete dipanggil setelah feedback selesai.
    /// </summary>
    public void ShowFeedback(bool isCorrect, Action onComplete = null, bool playSfx = true)
    {
        // hentikan coroutine lama jika ada
        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
            closeCoroutine = null;
        }

        if (feedbackPanel != null) feedbackPanel.SetActive(true);

        if (spinningLight != null)
        {
            spinningLight.gameObject.SetActive(true);
            spinningLight.localRotation = Quaternion.identity;
            DOTween.Kill(spinningLight);
            spinningLight.DORotate(new Vector3(0f, 0f, 360f), spinDuration, RotateMode.LocalAxisAdd)
                         .SetEase(Ease.Linear)
                         .SetLoops(-1, LoopType.Incremental);
        }

        // pilih karakter
        string selected = PlayerPrefs.GetString("SelectedCharacter", "Boy");
        Image activeImage = null;

        if (isCorrect)
        {
            if (characterHappy != null)
            {
                characterHappy.gameObject.SetActive(true);
                characterSad.gameObject.SetActive(false);

                if (selected == "Girl" && girlHappySprite != null) characterHappy.sprite = girlHappySprite;
                if (selected == "Boy" && boyHappySprite != null) characterHappy.sprite = boyHappySprite;

                activeImage = characterHappy;
            }
        }
        else
        {
            if (characterSad != null)
            {
                characterSad.gameObject.SetActive(true);
                characterHappy.gameObject.SetActive(false);

                if (selected == "Girl" && girlSadSprite != null) characterSad.sprite = girlSadSprite;
                if (selected == "Boy" && boySadSprite != null) characterSad.sprite = boySadSprite;

                activeImage = characterSad;
            }
        }

        // MAININ SFX hanya kalau playSfx == true
        if (playSfx && MusicManager.Instance != null)
        {
            MusicManager.Instance.PlayQuizSfx(isCorrect);
        }

        // animasi muncul karakter (zoom in)
        if (activeImage != null)
        {
            RectTransform rt = activeImage.rectTransform;
            rt.localScale = Vector3.zero;
            rt.DOScale(1.1f, 0.3f).SetEase(Ease.OutBack)
              .OnComplete(() =>
              {
                  rt.DOScale(1f, 0.2f).SetEase(Ease.OutSine);
              });
        }

        // mulai coroutine penutup
        closeCoroutine = StartCoroutine(CloseAfterDelay(feedbackDuration, onComplete));
    }

    private IEnumerator CloseAfterDelay(float delay, Action onComplete)
    {
        yield return new WaitForSeconds(delay);

        // stop spinning
        if (spinningLight != null)
        {
            DOTween.Kill(spinningLight);
            spinningLight.gameObject.SetActive(false);
        }

        // animasi keluar karakter
        if (characterHappy != null && characterHappy.gameObject.activeSelf)
        {
            RectTransform rt = characterHappy.rectTransform;
            rt.DOScale(0f, 0.25f).SetEase(Ease.InBack)
              .OnComplete(() => characterHappy.gameObject.SetActive(false));
        }

        if (characterSad != null && characterSad.gameObject.activeSelf)
        {
            RectTransform rt = characterSad.rectTransform;
            rt.DOScale(0f, 0.25f).SetEase(Ease.InBack)
              .OnComplete(() => characterSad.gameObject.SetActive(false));
        }

        yield return new WaitForSeconds(0.3f);

        if (feedbackPanel != null) feedbackPanel.SetActive(false);

        closeCoroutine = null;
        onComplete?.Invoke();
    }

    public void StopFeedbackImmediate()
    {
        if (closeCoroutine != null)
        {
            StopCoroutine(closeCoroutine);
            closeCoroutine = null;
        }

        if (spinningLight != null)
        {
            DOTween.Kill(spinningLight);
            spinningLight.gameObject.SetActive(false);
        }

        if (characterHappy != null) characterHappy.gameObject.SetActive(false);
        if (characterSad != null) characterSad.gameObject.SetActive(false);
        if (feedbackPanel != null) feedbackPanel.SetActive(false);
    }
}
