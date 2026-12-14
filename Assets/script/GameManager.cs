using System;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

[Serializable]
public class LevelConfig
{
    public string levelName = "Level 1";
    public int targetOrders = 5;
    public float timeLimit = 60f;
    public float npcSpawnInterval = 7f; // Makin kecil = NPC makin cepat datang
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public static int levelTerpilih = 0; // Tambahkan baris ini di bawah public static GameManager Instance;

    [Header("Referensi Spawner")]
    public CustomerSpawner customerSpawner;

    [Header("Pengaturan Level 1 - 3")]
    public LevelConfig[] levels = new LevelConfig[]
    {
        new LevelConfig { levelName = "Level 1", targetOrders = 5,  timeLimit = 60f, npcSpawnInterval = 7f },
        new LevelConfig { levelName = "Level 2", targetOrders = 8,  timeLimit = 75f, npcSpawnInterval = 5f },
        new LevelConfig { levelName = "Level 3", targetOrders = 12, timeLimit = 90f, npcSpawnInterval = 3.5f }
    };

    [Header("Teks UI (Isi di Inspector)")]
    public TMP_Text levelText;
    public TMP_Text orderText;
    public TMP_Text timerText;

    [Header("Panel Menang / Kalah")]
    public GameObject winPanel;
    public GameObject losePanel;

    int currentLevelIndex = 0;
    int completedOrders = 0;
    float timeRemaining = 0f;
    bool isGameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartLevel(levelTerpilih); // Ganti angka 0 jadi levelTerpilih
    }

    public void StartLevel(int index)
    {
        currentLevelIndex = index;
        completedOrders = 0;
        isGameOver = false;

        LevelConfig cfg = levels[currentLevelIndex];
        timeRemaining = cfg.timeLimit;

        if (customerSpawner != null)
        {
            customerSpawner.spawnInterval = cfg.npcSpawnInterval;
        }

        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (isGameOver) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            GameOver();
        }
        UpdateUI();
    }

    public void AddOrderCompleted()
    {
        if (isGameOver) return;

        completedOrders++;
        UpdateUI();

        if (completedOrders >= levels[currentLevelIndex].targetOrders)
        {
            LevelClear();
        }
    }

    void LevelClear()
    {
        isGameOver = true;
        AudioManager.Play(SfxType.Win);
        if (winPanel != null) winPanel.SetActive(true);
    }

    void GameOver()
    {
        isGameOver = true;
        AudioManager.Play(SfxType.Lose);
        if (losePanel != null) losePanel.SetActive(true);
    }

    public void NextLevel()
    {
        int next = currentLevelIndex + 1;
        if (next < levels.Length)
            StartLevel(next);
        else
            BackToMenu();
    }

    public void RetryLevel()
    {
        StartLevel(currentLevelIndex);
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void UpdateUI()
    {
        LevelConfig cfg = levels[currentLevelIndex];
        if (levelText != null) levelText.text = cfg.levelName;
        if (orderText != null) orderText.text = $"Order: {completedOrders} / {cfg.targetOrders}";
        if (timerText != null)
        {
            int sec = Mathf.CeilToInt(timeRemaining);
            timerText.text = $"{sec / 60:00}:{sec % 60:00}";
        }
    }
}