using UnityEngine;

public class IceBreakingHandler : MonoBehaviour
{
    public GameObject iceBreakingPanel; // Assign panel dari Inspector

    public void OnStartButtonPressed()
    {
        iceBreakingPanel.SetActive(false); // Sembunyikan panel

        MusicManager.Instance.PlayIceBreakingSong(() => {
            // Setelah lagu selesai
            iceBreakingPanel.SetActive(true); // Munculkan panel lagi
            MusicManager.Instance.FadeInMainMenuBgm(1f); // Main menu BGM kembali
        });
    }
}
