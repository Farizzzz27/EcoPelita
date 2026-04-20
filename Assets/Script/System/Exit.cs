using UnityEngine;

public class ExitGameButton : MonoBehaviour
{
    // Fungsi ini bisa dipanggil dari tombol di UI (OnClick)
    public void ExitGame()
    {
        // Kalau di editor Unity
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;

        // Kalau di Android atau Windows build
#elif UNITY_STANDALONE || UNITY_ANDROID
        Application.Quit();
        
        // Kalau di WebGL
#elif UNITY_WEBGL
        // WebGL tidak bisa "quit" aplikasi,
        // tapi bisa diarahkan ke halaman lain (misalnya halaman utama)
        Application.OpenURL("about:blank");
#endif
    }
}
