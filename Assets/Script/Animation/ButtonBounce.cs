using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ButtonBounce : MonoBehaviour
{
    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();

        if (button != null)
        {
            button.onClick.AddListener(AnimateButton);
        }
    }

    void AnimateButton()
    {
        // Skala ke 0.9 lalu balik ke 1 untuk efek ditekan
        transform.DOScale(0.9f, 0.1f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                transform.DOScale(1f, 0.1f).SetEase(Ease.OutBack);
            });
    }
}
