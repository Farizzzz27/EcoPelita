using UnityEngine;
using DG.Tweening;

public class SceneFadeIn : MonoBehaviour
{
    public CanvasGroup fadeGroup;

    void Start()
    {
        fadeGroup.alpha = 1f;
        fadeGroup.DOFade(0f, 2f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
    }
}
