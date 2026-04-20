using UnityEngine;
using UnityEngine.UI;

public class BorderSwitcher : MonoBehaviour
{
    public GameObject[] borders;
    public ScrollRect scrollRect;

    public GameObject nextButton;       // Tombol panah kanan
    public GameObject previousButton;   // Tombol panah kiri

    private int currentIndex = 0;

    void Start()
    {
        ResetToFirstBorder();
    }

    public void NextBorder()
    {
        borders[currentIndex].SetActive(false);
        currentIndex = (currentIndex + 1) % borders.Length;
        UpdateBorder();
    }

    public void PreviousBorder()
    {
        borders[currentIndex].SetActive(false);
        currentIndex = (currentIndex - 1 + borders.Length) % borders.Length;
        UpdateBorder();
    }

    void UpdateBorder()
    {
        for (int i = 0; i < borders.Length; i++)
        {
            borders[i].SetActive(i == currentIndex);
        }

        if (scrollRect != null)
        {
            scrollRect.verticalNormalizedPosition = 1f;
        }

        // Update visibility tombol navigasi
        if (previousButton != null)
            previousButton.SetActive(currentIndex > 0);

        if (nextButton != null)
            nextButton.SetActive(currentIndex < borders.Length - 1);
    }

    public void ResetToFirstBorder()
    {
        currentIndex = 0;
        UpdateBorder();
    }
}
