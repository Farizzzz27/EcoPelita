using UnityEngine;

public class DropZonePlopSound : MonoBehaviour
{
    public AudioClip plopSound;
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayPlop()
    {
        if (plopSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(plopSound);
        }
    }
}
