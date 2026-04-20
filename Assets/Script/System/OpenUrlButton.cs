using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonBounceLink : MonoBehaviour
{
    [Header("Link URL")]
    public string url = "https://www.youtube.com"; // default link (bisa diganti di Inspector)

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(() =>
            {
                AnimateButton();
                OpenLink();
            });
        }
    }

    void AnimateButton()
    {
        // skala ke 0.9f lalu balik ke 1f biar keliatan ditekan
        transform.DOScale(0.9f, 0.1f).OnComplete(() =>
        {
            transform.DOScale(1f, 0.1f);
        });
    }

    void OpenLink()
    {
        if (!string.IsNullOrEmpty(url))
        {
            Application.OpenURL(url);
        }
    }
}
