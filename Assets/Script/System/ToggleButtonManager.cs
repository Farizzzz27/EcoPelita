using UnityEngine;
using UnityEngine.UI;

public class ToggleButtonManager : MonoBehaviour
{
    public Button musicButton;
    public Button sfxButton;

    public Image musicButtonImage;
    public Image sfxButtonImage;

    public Sprite musicOnSprite;
    public Sprite musicOffSprite;
    public Sprite sfxOnSprite;
    public Sprite sfxOffSprite;

    private void Start()
    {
        if (MusicManager.Instance == null) return;

        musicButton.onClick.RemoveAllListeners();
        musicButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.ToggleMusic();
            UpdateToggleIcons();
        });

        sfxButton.onClick.RemoveAllListeners();
        sfxButton.onClick.AddListener(() =>
        {
            MusicManager.Instance.ToggleSfx();
            UpdateToggleIcons();
        });

        UpdateToggleIcons();
    }

    private void OnEnable()
    {
        if (MusicManager.Instance != null)
        {
            UpdateToggleIcons();
        }
    }

    private void UpdateToggleIcons()
    {
        if (musicButtonImage != null)
        {
            musicButtonImage.sprite = MusicManager.Instance.isMusicOn ? musicOnSprite : musicOffSprite;
        }

        if (sfxButtonImage != null)
        {
            sfxButtonImage.sprite = MusicManager.Instance.isSfxOn ? sfxOnSprite : sfxOffSprite;
        }
    }
}
