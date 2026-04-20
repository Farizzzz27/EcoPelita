using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class MenuAnimation : MonoBehaviour
{
    public Button menuButton;
    public RectTransform[] buttons; // Masukkan InfoButton, MusicButton, SoundButton
    public float duration = 0.3f; // Durasi animasi
    public float fixedX = -10f; // Posisi X yang tetap
    public float[] customYOffsets; // Array untuk mengatur Y masing-masing tombol

    private bool isOpen = false;

    void Start()
    {
        menuButton.onClick.AddListener(ToggleMenu);
        CloseMenuInstant();
    }

    void ToggleMenu()
    {
        if (isOpen)
        {
            CloseMenu();
        }
        else
        {
            OpenMenu();
        }
    }

    void OpenMenu()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            buttons[i].gameObject.SetActive(true); // Aktifkan sebelum animasi
            Vector2 newPos = buttons[i].anchoredPosition;
            newPos.x = fixedX; // Tetapkan X tetap
            newPos.y = -customYOffsets[i]; // Gunakan nilai Y sesuai array
            buttons[i].DOAnchorPos(newPos, duration).SetEase(Ease.OutBack);
        }
        isOpen = true;
    }

    void CloseMenu()
    {
        int totalButtons = buttons.Length;
        int completedAnimations = 0;

        for (int i = 0; i < totalButtons; i++)
        {
            Vector2 newPos = buttons[i].anchoredPosition;
            newPos.x = fixedX; // Tetapkan X tetap
            newPos.y = 0; // Kembalikan Y ke posisi awal

            buttons[i].DOAnchorPos(newPos, duration).SetEase(Ease.InBack).OnComplete(() =>
            {
                completedAnimations++;
                if (completedAnimations == totalButtons) // Pastikan semua animasi selesai dulu
                {
                    foreach (var btn in buttons)
                    {
                        btn.gameObject.SetActive(false);
                    }
                }
            });
        }

        isOpen = false;
    }

    public void CloseMenuInstant()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            Vector2 newPos = buttons[i].anchoredPosition;
            newPos.x = fixedX; // Tetapkan X tetap
            newPos.y = 0; // Posisi awal Y
            buttons[i].anchoredPosition = newPos;
            buttons[i].gameObject.SetActive(false);
        }
    }
}