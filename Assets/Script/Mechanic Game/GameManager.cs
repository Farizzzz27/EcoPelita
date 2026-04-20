using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int score = 0;
    public int nyawa = 3;

    public Image[] nyawaIcons;
    public Sprite nyawaPenuh;
    public Sprite nyawaKosong;
    public Text scoreText;

    [Header("Endless Mode Settings")]
    public GameObject[] prefabSampah;
    public Transform[] slotSpawnSampah;

    [Header("UI Settings")]
    public GameObject gameOverPanel;
    public Text gameOverScoreText;

    void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        SpawnSampah();
        UpdateUI();
        StartCoroutine(StartGameWithDelay());
    }

    IEnumerator StartGameWithDelay()
    {
        yield return new WaitForSeconds(3f);
    }

    public void TambahSkor(int nilai)
    {
        score += nilai;
        UpdateUI();
    }

    public void KurangiNyawa()
    {
        if (nyawa > 0)
        {
            nyawa--;
            UpdateUI();

            if (nyawa <= 0)
            {
                Debug.Log("Game Over!");
                ShowGameOverPanel();
            }
        }
    }

    void UpdateUI()
    {
        scoreText.text = score.ToString();

        for (int i = 0; i < nyawaIcons.Length; i++)
        {
            nyawaIcons[i].sprite = i < nyawa ? nyawaPenuh : nyawaKosong;
        }
    }

    public void SpawnSampah()
    {
        if (prefabSampah.Length < slotSpawnSampah.Length)
        {
            Debug.LogWarning("Jumlah prefab sampah kurang dari jumlah slot!");
            return;
        }

        GameObject[] shuffledPrefabs = prefabSampah.OrderBy(x => Random.value).ToArray();

        for (int i = 0; i < slotSpawnSampah.Length; i++)
        {
            GameObject sampah = Instantiate(shuffledPrefabs[i], slotSpawnSampah[i]);
            RectTransform rt = sampah.GetComponent<RectTransform>();
            if (rt != null)
                rt.anchoredPosition = Vector2.zero;
        }
    }

    public void ShowGameOverPanel()
    {
        MusicManager.Instance.FadeOutBgm(1f);
        MusicManager.Instance.PlayGameOverSound();

        gameOverScoreText.text = "Score Akhir: " + score.ToString();
        gameOverPanel.SetActive(true);
    }

    public void RetryGame()
    {
        score = 0;
        nyawa = 3;

        UpdateUI();

        // Bersihkan sampah lama
        foreach (Transform slot in slotSpawnSampah)
        {
            foreach (Transform child in slot)
            {
                Destroy(child.gameObject);
            }
        }

        // Spawn ulang sampah
        SpawnSampah();

        // Tutup panel GameOver
        gameOverPanel.SetActive(false);

        // BGM gameplay aktif lagi
        MusicManager.Instance.FadeInGameplayBgm(1f);
    }

    public void CekDanSpawnLagi()
    {
        if (AllSlotKosong() && nyawa > 0)
        {
            SpawnSampah();
        }
    }

    private bool AllSlotKosong()
    {
        foreach (Transform slot in slotSpawnSampah)
        {
            if (slot.childCount > 0)
                return false;
        }
        return true;
    }
}
