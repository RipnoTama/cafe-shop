using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sumber Suara")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Slider Settings (Opsional)")]
    public Slider bgmSlider;
    public Slider sfxSlider;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (Instance != this) return;

        float volBGM = GetBGM();
        float volSFX = GetSFX();

        SetBGM(volBGM);
        SetSFX(volSFX);

        if (bgmSlider != null)
        {
            bgmSlider.value = volBGM;
            bgmSlider.onValueChanged.AddListener(SetBGM);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = volSFX;
            sfxSlider.onValueChanged.AddListener(SetSFX);
        }
    }

    // --- FUNGSI BAWAAN TEMANMU (Dipanggil oleh OpeningMenu.cs) ---
    public float GetBGM()
    {
        return PlayerPrefs.GetFloat("VolBGM", 1f);
    }

    public void SetBGM(float nilai)
    {
        if (bgmSource != null) bgmSource.volume = nilai;
        PlayerPrefs.SetFloat("VolBGM", nilai);
    }

    public float GetSFX()
    {
        return PlayerPrefs.GetFloat("VolSFX", 1f);
    }

    public void SetSFX(float nilai)
    {
        if (sfxSource != null) sfxSource.volume = nilai;
        PlayerPrefs.SetFloat("VolSFX", nilai);
    }

    // --- FUNGSI TAMBAHAN ---
    public void SetVolumeBGM(float nilai) => SetBGM(nilai);
    public void SetVolumeSFX(float nilai) => SetSFX(nilai);

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }

    public void ToggleBGM()
    {
        float baru = GetBGM() > 0f ? 0f : 1f;
        SetBGM(baru);
    }

    public void ToggleSFX()
    {
        float baru = GetSFX() > 0f ? 0f : 1f;
        SetSFX(baru);
    }
}