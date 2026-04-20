using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class MusicManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;
    public AudioSource iceBreakingSource;   // NEW: dedicated source for ice breaking

    [Header("BGM Clips")]
    public AudioClip mainMenuBgm;
    public AudioClip gameplayBgm;

    [Header("Ice Breaking Clip (assign in inspector)")]
    public AudioClip iceBreakingClip;

    [Header("SFX Clips")]
    public AudioClip sfxButtonClip;
    public AudioClip sfxSampahMasuk;
    public AudioClip sfxGameOver;

    [Header("Quiz SFX Clips")]
    public AudioClip sfxJawabanBenar;
    public AudioClip sfxJawabanSalah;

    [Header("SFX Apresiasi")]
    public AudioClip sfxApresiasiWin;

    public bool isMusicOn = true;
    public bool isSfxOn = true;

    public bool IsPlayingIceBreaking { get; private set; } = false;

    private static MusicManager instance;
    public static MusicManager Instance => instance;

    private float defaultBgmVolume = 0.6f;
    private string[] scenesWithoutBgm = { "LoadingScene" };

    // state for resume
    private float savedBgmTime = 0f;
    private Coroutine playIceCoroutine = null;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
            bgmSource.volume = defaultBgmVolume;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.volume = 1f;
        }

        if (iceBreakingSource == null)
        {
            iceBreakingSource = gameObject.AddComponent<AudioSource>();
            iceBreakingSource.playOnAwake = false;
            iceBreakingSource.loop = false;
            iceBreakingSource.volume = 1f;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        isMusicOn = PlayerPrefs.GetInt("MusicOn", 1) == 1;
        isSfxOn = PlayerPrefs.GetInt("SfxOn", 1) == 1;

        bgmSource.mute = !isMusicOn;
        sfxSource.mute = !isSfxOn;
        iceBreakingSource.mute = !isMusicOn;

        PlayBgmForCurrentScene();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayBgmForCurrentScene();
    }

    private void PlayBgmForCurrentScene()
    {
        if (bgmSource == null) return;

        string sceneName = SceneManager.GetActiveScene().name;

        if (Array.Exists(scenesWithoutBgm, name => name == sceneName))
        {
            if (bgmSource.isPlaying)
                bgmSource.Stop();
            return;
        }

        AudioClip selectedClip = null;
        if (sceneName == "MainMenu")
            selectedClip = mainMenuBgm;
        if (sceneName == "Gameplay")
            selectedClip = gameplayBgm;
        else if (sceneName == "Gameplay2")
            selectedClip = gameplayBgm;

        if (selectedClip != null && bgmSource.clip != selectedClip)
        {
            bgmSource.clip = selectedClip;
            bgmSource.volume = defaultBgmVolume;
            bgmSource.Play();
        }
        else if (selectedClip == null)
        {
            if (bgmSource.isPlaying)
                bgmSource.Stop();
        }
    }

    // === TOGGLE ===
    public void ToggleMusic()
    {
        isMusicOn = !isMusicOn;
        bgmSource.mute = !isMusicOn;
        iceBreakingSource.mute = !isMusicOn;
        PlayerPrefs.SetInt("MusicOn", isMusicOn ? 1 : 0);
    }

    public void ToggleSfx()
    {
        isSfxOn = !isSfxOn;
        sfxSource.mute = !isSfxOn;
        PlayerPrefs.SetInt("SfxOn", isSfxOn ? 1 : 0);

        PlaySfx(sfxButtonClip);
    }

    // === SFX ===
    public void PlaySfx(AudioClip clip)
    {
        if (sfxSource != null && clip != null && isSfxOn)
            sfxSource.PlayOneShot(clip);
    }

    public void PlayTrashSfx() => PlaySfx(sfxSampahMasuk);
    public void PlayGameOverSound() => PlaySfx(sfxGameOver);

    // === BGM FADE HELPERS ===
    public void FadeOutBgm(float duration = 1f)
    {
        if (bgmSource != null && bgmSource.isPlaying)
            StartCoroutine(FadeOutAndStopCoroutine(duration));
    }

    public void FadeInGameplayBgm(float duration = 1f)
    {
        if (bgmSource != null && gameplayBgm != null)
            StartCoroutine(FadeInCoroutine(gameplayBgm, duration));
    }

    public void PlayQuizSfx(bool correct)
    {
        if (correct)
            PlaySfx(sfxJawabanBenar);
        else
            PlaySfx(sfxJawabanSalah);
    }

    public void FadeInMainMenuBgm(float duration = 1f)
    {
        if (bgmSource != null && mainMenuBgm != null)
            StartCoroutine(FadeInCoroutine(mainMenuBgm, duration));
    }

    private IEnumerator FadeOutAndStopCoroutine(float duration)
    {
        float startVolume = bgmSource.volume;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, t / duration);
            yield return null;
        }

        bgmSource.Stop();
        bgmSource.volume = startVolume;
    }

    private IEnumerator FadeOutAndPauseBgm(float duration)
    {
        if (bgmSource == null || !bgmSource.isPlaying)
            yield break;

        float startVolume = bgmSource.volume;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(startVolume, 0f, t / duration);
            yield return null;
        }

        savedBgmTime = bgmSource.time;
        bgmSource.Pause();
        bgmSource.volume = startVolume;
    }

    private IEnumerator FadeInResumeBgm(float duration)
    {
        if (bgmSource == null) yield break;

        if (bgmSource.clip == null && mainMenuBgm != null)
            bgmSource.clip = mainMenuBgm;

        bgmSource.time = savedBgmTime;
        bgmSource.UnPause();
        bgmSource.volume = 0f;

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(0f, defaultBgmVolume, t / duration);
            yield return null;
        }

        bgmSource.volume = defaultBgmVolume;
    }

    private IEnumerator FadeInCoroutine(AudioClip clip, float duration)
    {
        if (bgmSource == null || clip == null)
            yield break;

        bgmSource.clip = clip;
        bgmSource.volume = 0f;
        bgmSource.Play();

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            bgmSource.volume = Mathf.Lerp(0f, defaultBgmVolume, t / duration);
            yield return null;
        }

        bgmSource.volume = defaultBgmVolume;
    }

    // === ICE BREAKING ===
    public void PlayIceBreakingSong(Action onSongComplete = null, float fadeDuration = 0.6f)
    {
        if (playIceCoroutine != null)
            StopCoroutine(playIceCoroutine);

        playIceCoroutine = StartCoroutine(PlayIceBreakingCoroutine(onSongComplete, fadeDuration));
    }

    private IEnumerator PlayIceBreakingCoroutine(Action onSongComplete, float fadeDuration)
    {
        IsPlayingIceBreaking = true;

        yield return StartCoroutine(FadeOutAndPauseBgm(fadeDuration));

        if (iceBreakingClip != null && iceBreakingSource != null && isMusicOn)
        {
            iceBreakingSource.clip = iceBreakingClip;
            iceBreakingSource.volume = 1f;
            iceBreakingSource.Play();

            yield return new WaitWhile(() => iceBreakingSource != null && iceBreakingSource.isPlaying);
        }
        else
        {
            yield return null;
        }

        yield return StartCoroutine(FadeInResumeBgm(fadeDuration));

        IsPlayingIceBreaking = false;
        playIceCoroutine = null;
        onSongComplete?.Invoke();
    }

    public void StopIceBreakingSong(float fadeDuration = 0.3f)
    {
        if (playIceCoroutine != null)
        {
            StopCoroutine(playIceCoroutine);
            playIceCoroutine = null;
        }

        if (iceBreakingSource != null && iceBreakingSource.isPlaying)
            iceBreakingSource.Stop();

        IsPlayingIceBreaking = false;
        StartCoroutine(FadeInResumeBgm(fadeDuration));
    }
}
