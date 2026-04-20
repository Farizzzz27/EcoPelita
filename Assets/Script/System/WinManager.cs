using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.SceneManagement; // tambahin ini

public class WinManager : MonoBehaviour
{
    [Header("Panel Win")]
    public GameObject panelWin;
    public RectTransform judul;
    public RectTransform border;
    public Text scoreText;
    public RectTransform buttonNext;
    public RectTransform buttonHome;
    public RectTransform indoPanel;
    public Text indoText;

    [Header("Posisi Animasi")]
    public float judulStartY = 500f;
    public float judulEndY = 0f;
    public float borderStartY = 500f;
    public float borderEndY = 0f;

    [Header("Animasi")]
    public float animDuration = 0.6f;
    public float popupScale = 1.2f;
    public float popupDuration = 0.4f;

    public void ShowWin(int score)
    {
        panelWin.SetActive(true);

        if (scoreText != null)
            scoreText.text = score.ToString();

        // Reset posisi sebelum animasi
        if (judul != null)
            judul.anchoredPosition = new Vector2(judul.anchoredPosition.x, judulStartY);

        if (border != null)
            border.anchoredPosition = new Vector2(border.anchoredPosition.x, borderStartY);

        if (scoreText != null)
            scoreText.transform.localScale = Vector3.zero;

        if (buttonNext != null)
            buttonNext.localScale = Vector3.zero;

        if (buttonHome != null)
            buttonHome.localScale = Vector3.zero;

        if (indoPanel != null)
            indoPanel.localScale = Vector3.zero;

        if (indoText != null)
            indoText.transform.localScale = Vector3.zero;

        // Animasi berurutan
        Sequence seq = DOTween.Sequence();

        if (judul != null)
            seq.Append(judul.DOAnchorPosY(judulEndY, animDuration).SetEase(Ease.OutBack));

        if (border != null)
            seq.Append(border.DOAnchorPosY(borderEndY, animDuration).SetEase(Ease.OutBack));

        if (scoreText != null)
        {
            seq.Append(scoreText.transform.DOScale(popupScale, popupDuration).SetEase(Ease.OutBack));
            seq.Append(scoreText.transform.DOScale(1f, 0.2f));
        }

        if (buttonNext != null)
        {
            seq.Append(buttonNext.DOScale(popupScale, popupDuration).SetEase(Ease.OutBack));
            seq.Append(buttonNext.DOScale(1f, 0.2f));
        }

        // Callback akhir animasi
        seq.OnComplete(() =>
        {
            if (MusicManager.Instance != null && MusicManager.Instance.sfxApresiasiWin != null)
            {
                MusicManager.Instance.PlaySfx(MusicManager.Instance.sfxApresiasiWin);
            }
        });
    }

    // Fungsi dipanggil tombol Next
    public void OnNextClicked()
    {
        if (buttonNext != null)
            buttonNext.gameObject.SetActive(false);

        Sequence seq = DOTween.Sequence();

        if (indoPanel != null)
        {
            indoPanel.gameObject.SetActive(true);
            indoPanel.localScale = Vector3.zero;
            seq.Append(indoPanel.DOScale(popupScale, popupDuration).SetEase(Ease.OutBack));
            seq.Append(indoPanel.DOScale(1f, 0.2f));
        }

        if (indoText != null)
        {
            indoText.gameObject.SetActive(true);
            indoText.transform.localScale = Vector3.zero;
            seq.Append(indoText.transform.DOScale(popupScale, popupDuration).SetEase(Ease.OutBack));
            seq.Append(indoText.transform.DOScale(1f, 0.2f));
        }

        if (buttonHome != null)
        {
            buttonHome.gameObject.SetActive(true);
            buttonHome.localScale = Vector3.zero;
            seq.Append(buttonHome.DOScale(popupScale, popupDuration).SetEase(Ease.OutBack));
            seq.Append(buttonHome.DOScale(1f, 0.2f));
        }
    }

}
