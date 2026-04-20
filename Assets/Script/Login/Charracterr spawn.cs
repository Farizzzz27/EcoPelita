using UnityEngine;
using DG.Tweening;
using System.Collections;

public class CharacterSpawner : MonoBehaviour
{
    public GameObject boyPrefab;
    public GameObject girlPrefab;
    public Transform spawnPoint;

    private Animator clonedAnimator;
    public float headshakeDuration = 3f;
    public float transitionDuration = 0.3f; // Durasi transisi untuk mulus

    // Static: hanya untuk 1 sesi game
    private static bool hasPlayedHeadshake;

    void Awake()
    {
        // Ambil status headshake dari PlayerPrefs. Default 0 jika belum pernah dimainkan.
        hasPlayedHeadshake = false;
    }

    void OnEnable()
    {
        string selected = PlayerPrefs.GetString("SelectedCharacter", "Boy");
        GameObject character;

        if (selected == "Boy")
            character = Instantiate(boyPrefab);
        else
            character = Instantiate(girlPrefab);

        character.transform.SetParent(spawnPoint, false);
        character.transform.SetAsFirstSibling();

        Animator animator = character.GetComponent<Animator>();
        if (animator != null)
        {
            clonedAnimator = animator;
            animator.enabled = true;

            if (PanelManager.Instance != null && PanelManager.Instance.hasReturnedFromPanel)
            {
                // Kembali dari panel, Blink saja
                animator.SetBool("IsBlinking", true);
                Debug.Log("Kembali dari panel, mainkan Blink.");
                PanelManager.Instance.hasReturnedFromPanel = false; // Reset flag panel
            }
            else if (!hasPlayedHeadshake)
            {
                // Pertama kali main, mainkan Headshake lalu Blink
                animator.SetBool("IsBlinking", false);  // Pastikan headshake tidak dipengaruhi oleh blink
                animator.SetTrigger("HeadshakeTrigger");  // Jalankan animasi headshake

                // Tunggu headshake selesai sebelum memulai animasi blink
                StartCoroutine(WaitForHeadshakeAndTriggerBlink());
                hasPlayedHeadshake = true;
                PlayerPrefs.SetInt("HasPlayedHeadshake", 1); // Simpan status di PlayerPrefs
                Debug.Log("Pertama kali main, mainkan Headshake, lanjut Blink.");
            }
            else
            {
                // Sudah pernah headshake, tetap Blink
                animator.SetBool("IsBlinking", true);  // Jalankan Blink
                Debug.Log("Bukan dari panel, tapi Headshake sudah pernah, jadi Blink.");
            }
        }
        else
        {
            Debug.LogError("Animator tidak ditemukan pada karakter!");
        }
    }

    private IEnumerator WaitForHeadshakeAndTriggerBlink()
    {
        // Tunggu animasi headshake selesai
        yield return new WaitForSeconds(headshakeDuration);  // Sesuaikan dengan durasi headshake yang sesuai

        // Pastikan animasi Headshake selesai sebelum Blink
        if (clonedAnimator != null)
        {
            // Transisi dengan durasi untuk Blink, jika perlu
            clonedAnimator.SetBool("IsBlinking", true); // Mulai animasi Blink
            Debug.Log("Headshake selesai, animasi Blink dimulai.");
        }
    }
}
