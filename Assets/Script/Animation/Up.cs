using UnityEngine;
using DG.Tweening;

public class DropOrUp : MonoBehaviour
{
    public RectTransform title;
    public float targetY = 160f;
    public float duration = 1.5f;  // Durasi default untuk animasi
    public bool isFromTop = true;
    public bool playOnStart = false;

    private Vector2 startPos;
    public bool isDropped { get; private set; } = false;

    void Start()
    {
        // Menentukan posisi awal berdasarkan 'isFromTop'
        float startY = isFromTop ? 900f : -900f;
        startPos = new Vector2(title.anchoredPosition.x, startY);

        // Jika playOnStart aktif, jalankan animasi saat awal
        if (playOnStart)
            PlayTitleDrop(duration, Ease.OutQuart); // Menambahkan parameter durasi dan easing
    }

    // Memodifikasi PlayTitleDrop untuk menerima durasi dan easing
    public void PlayTitleDrop(float duration, Ease easeType)
    {
        title.anchoredPosition = startPos; // Menetapkan posisi awal
        title.DOAnchorPosY(targetY, duration).SetEase(easeType);  // Menggunakan durasi dan easing dari parameter
    }
}

