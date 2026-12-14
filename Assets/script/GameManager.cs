using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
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

    public static int levelTerpilih = 0;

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

    [Header("Ukuran & Gaya Teks UI")]
    public float levelFontSize = 42f;
    public float orderFontSize = 48f;
    public float timerFontSize = 54f;
    public float lowTimeFontSize = 64f;
    public float popScale = 1.18f;
    public float popDuration = 0.16f;
    public Color normalTimerColor = Color.white;
    public Color lowTimeTimerColor = new Color(1f, 0.32f, 0.32f);

    [Header("Panel Menang / Kalah")]
    public GameObject winPanel;
    public GameObject losePanel;
    public float panelAppearDuration = 0.25f;

    [Header("Tombol GameObject Panel (Isi di Inspector)")]
    public GameObject nextLevelObject;
    public GameObject retryWinObject;
    public GameObject menuWinObject;
    public GameObject retryLoseObject;
    public GameObject menuLoseObject;

    [Header("GameObject Interaktif Tambahan")]
    public List<GameObject> animatedObjects = new List<GameObject>();
    public float objectHoverScale = 1.08f;
    public float objectPressScale = 0.92f;
    public float objectAnimSpeed = 14f;

    int currentLevelIndex = 0;
    int completedOrders = 0;
    float timeRemaining = 0f;
    bool isGameOver = false;
    int lastDisplayedSec = -1;

    Coroutine orderPopRoutine;
    Coroutine panelAnimRoutine;
    Vector3 orderBaseScale = Vector3.one;
    Vector3 timerBaseScale = Vector3.one;

    readonly Dictionary<RectTransform, Vector3> objectBaseScales = new Dictionary<RectTransform, Vector3>();
    readonly Dictionary<RectTransform, Vector3> objectTargetScales = new Dictionary<RectTransform, Vector3>();
    readonly HashSet<RectTransform> hoveredObjects = new HashSet<RectTransform>();
    readonly HashSet<RectTransform> pressedObjects = new HashSet<RectTransform>();

    void Awake()
    {
        Instance = this;
        if (orderText != null) orderBaseScale = orderText.rectTransform.localScale;
        if (timerText != null) timerBaseScale = timerText.rectTransform.localScale;

        SetupInteractiveObjects();
    }

    void Start()
    {
        StartLevel(levelTerpilih);
    }

    void SetupInteractiveObjects()
    {
        RegisterClickableObject(nextLevelObject, NextLevel);
        RegisterClickableObject(retryWinObject, RetryLevel);
        RegisterClickableObject(menuWinObject, BackToMenu);
        RegisterClickableObject(retryLoseObject, RetryLevel);
        RegisterClickableObject(menuLoseObject, BackToMenu);

        foreach (GameObject obj in animatedObjects)
        {
            RegisterScaleAnimationOnly(obj);
        }
    }

    void RegisterClickableObject(GameObject obj, Action onClickAction)
    {
        if (obj == null) return;
        RegisterScaleAnimationOnly(obj);

        EventTrigger trigger = GetOrAddEventTrigger(obj);
        AddTriggerEntry(trigger, EventTriggerType.PointerClick, _ => onClickAction?.Invoke());
    }

    void RegisterScaleAnimationOnly(GameObject obj)
    {
        if (obj == null) return;
        RectTransform rt = obj.GetComponent<RectTransform>();
        if (rt == null || objectBaseScales.ContainsKey(rt)) return;

        objectBaseScales[rt] = rt.localScale;
        objectTargetScales[rt] = rt.localScale;

        EventTrigger trigger = GetOrAddEventTrigger(obj);

        AddTriggerEntry(trigger, EventTriggerType.PointerEnter, _ =>
        {
            hoveredObjects.Add(rt);
            RefreshObjectTarget(rt);
        });

        AddTriggerEntry(trigger, EventTriggerType.PointerExit, _ =>
        {
            hoveredObjects.Remove(rt);
            pressedObjects.Remove(rt);
            RefreshObjectTarget(rt);
        });

        AddTriggerEntry(trigger, EventTriggerType.PointerDown, _ =>
        {
            pressedObjects.Add(rt);
            RefreshObjectTarget(rt);
        });

        AddTriggerEntry(trigger, EventTriggerType.PointerUp, _ =>
        {
            pressedObjects.Remove(rt);
            RefreshObjectTarget(rt);
        });
    }

    EventTrigger GetOrAddEventTrigger(GameObject obj)
    {
        EventTrigger trigger = obj.GetComponent<EventTrigger>();
        if (trigger == null) trigger = obj.AddComponent<EventTrigger>();
        return trigger;
    }

    void AddTriggerEntry(EventTrigger trigger, EventTriggerType eventType, Action<BaseEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = eventType };
        entry.callback.AddListener(data => callback(data));
        trigger.triggers.Add(entry);
    }

    void RefreshObjectTarget(RectTransform rt)
    {
        if (!objectBaseScales.TryGetValue(rt, out Vector3 baseScale)) return;

        if (pressedObjects.Contains(rt))
            objectTargetScales[rt] = baseScale * objectPressScale;
        else if (hoveredObjects.Contains(rt))
            objectTargetScales[rt] = baseScale * objectHoverScale;
        else
            objectTargetScales[rt] = baseScale;
    }

    void ResetAnimatedObjects()
    {
        hoveredObjects.Clear();
        pressedObjects.Clear();
        foreach (KeyValuePair<RectTransform, Vector3> pair in objectBaseScales)
        {
            if (pair.Key == null) continue;
            objectTargetScales[pair.Key] = pair.Value;
            pair.Key.localScale = pair.Value;
        }
    }

    void ApplyFontSizes()
    {
        if (levelText != null) levelText.fontSize = levelFontSize;
        if (orderText != null)
        {
            orderText.fontSize = orderFontSize;
            orderText.rectTransform.localScale = orderBaseScale;
        }
        if (timerText != null)
        {
            timerText.fontSize = timerFontSize;
            timerText.color = normalTimerColor;
            timerText.rectTransform.localScale = timerBaseScale;
        }
    }

    public void StartLevel(int index)
    {
        currentLevelIndex = index;
        completedOrders = 0;
        isGameOver = false;
        lastDisplayedSec = -1;

        LevelConfig cfg = levels[currentLevelIndex];
        timeRemaining = cfg.timeLimit;

        if (customerSpawner != null)
        {
            customerSpawner.spawnInterval = cfg.npcSpawnInterval;
        }

        if (panelAnimRoutine != null) StopCoroutine(panelAnimRoutine);
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        ResetAnimatedObjects();
        ApplyFontSizes();
        UpdateLevelAndOrderUI();
        UpdateTimerUI(force: true);
    }

    void Update()
    {
        UpdateAnimatedObjects();

        if (isGameOver) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            UpdateTimerUI(force: true);
            GameOver();
            return;
        }

        UpdateTimerUI();
    }

    void UpdateAnimatedObjects()
    {
        foreach (KeyValuePair<RectTransform, Vector3> pair in objectTargetScales)
        {
            RectTransform rt = pair.Key;
            if (rt == null || !rt.gameObject.activeInHierarchy) continue;

            rt.localScale = Vector3.Lerp(
                rt.localScale,
                pair.Value,
                Time.unscaledDeltaTime * objectAnimSpeed
            );
        }
    }

    public void AddOrderCompleted()
    {
        if (isGameOver) return;

        completedOrders++;
        UpdateLevelAndOrderUI();
        TriggerOrderPop();

        if (completedOrders >= levels[currentLevelIndex].targetOrders)
        {
            LevelClear();
        }
    }

    void TriggerOrderPop()
    {
        if (orderText == null) return;
        if (orderPopRoutine != null) StopCoroutine(orderPopRoutine);
        orderPopRoutine = StartCoroutine(PopScaleRoutine(orderText.rectTransform, orderBaseScale, popScale, popDuration));
    }

    IEnumerator PopScaleRoutine(RectTransform target, Vector3 baseScale, float peakMultiplier, float duration)
    {
        float half = duration * 0.5f;
        float t = 0f;
        Vector3 peakScale = baseScale * peakMultiplier;

        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            target.localScale = Vector3.Lerp(baseScale, peakScale, t / half);
            yield return null;
        }

        t = 0f;
        while (t < half)
        {
            t += Time.unscaledDeltaTime;
            target.localScale = Vector3.Lerp(peakScale, baseScale, t / half);
            yield return null;
        }

        target.localScale = baseScale;
    }

    void LevelClear()
    {
        isGameOver = true;
        AudioManager.Play(SfxType.Win);
        ShowEndPanel(winPanel, losePanel);
    }

    void GameOver()
    {
        isGameOver = true;
        AudioManager.Play(SfxType.Lose);
        ShowEndPanel(losePanel, winPanel);
    }

    void ShowEndPanel(GameObject panelToShow, GameObject panelToHide)
    {
        if (panelToHide != null) panelToHide.SetActive(false);
        if (panelToShow == null) return;

        ResetAnimatedObjects();
        if (panelAnimRoutine != null) StopCoroutine(panelAnimRoutine);
        panelAnimRoutine = StartCoroutine(AnimatePanelIn(panelToShow));
    }

    IEnumerator AnimatePanelIn(GameObject panel)
    {
        panel.SetActive(true);
        RectTransform rt = panel.GetComponent<RectTransform>();
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null) cg = panel.AddComponent<CanvasGroup>();

        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = true;

        Vector3 startScale = Vector3.one * 0.85f;
        Vector3 endScale = Vector3.one;
        if (rt != null) rt.localScale = startScale;

        float t = 0f;
        while (t < panelAppearDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / panelAppearDuration);
            float easeOut = 1f - Mathf.Pow(1f - p, 3f);

            cg.alpha = easeOut;
            if (rt != null) rt.localScale = Vector3.Lerp(startScale, endScale, easeOut);
            yield return null;
        }

        cg.alpha = 1f;
        if (rt != null) rt.localScale = endScale;
        cg.interactable = true;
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

    void UpdateLevelAndOrderUI()
    {
        LevelConfig cfg = levels[currentLevelIndex];
        if (levelText != null) levelText.text = cfg.levelName;
        if (orderText != null)
        {
            orderText.text = $"Order <b>{completedOrders}</b> <size=75%>/ {cfg.targetOrders}</size>";
        }
    }

    void UpdateTimerUI(bool force = false)
    {
        if (timerText == null) return;

        int sec = Mathf.CeilToInt(timeRemaining);
        if (!force && sec == lastDisplayedSec) return;

        lastDisplayedSec = sec;
        timerText.text = $"{sec / 60:00}:{sec % 60:00}";

        bool isLowTime = sec <= 10 && sec > 0;
        timerText.fontSize = isLowTime ? lowTimeFontSize : timerFontSize;
        timerText.color = isLowTime ? lowTimeTimerColor : normalTimerColor;
        timerText.rectTransform.localScale = isLowTime ? timerBaseScale * 1.08f : timerBaseScale;
    }
}