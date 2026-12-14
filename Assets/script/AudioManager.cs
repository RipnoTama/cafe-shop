using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Daftar jenis efek suara. Tambah baris BARU DI PALING BAWAH jika butuh suara lain.
public enum SfxType
{
    Click,          // klik tombol
    CupSpawn,       // gelas muncul dari rak
    AddIngredient,  // klik bahan (kopi, air, susu)
    Happy,          // pelanggan senang
    Wrong,          // salah pesanan
    Angry,          // pelanggan pergi kesal / kelamaan
    Win,            // menang
    Lose,           // kalah
    DrinkReady,     // minuman berhasil diracik
    DrinkFail,      // takaran salah
    CustomerArrive  // pelanggan datang
}

[System.Serializable]
public class SfxEntry
{
    public SfxType type;
    public AudioClip clip;
    [Range(0f, 1f)] public float volume = 1f;
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sumber Suara")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("Daftar Efek Suara (semua SFX diisi di sini)")]
    public SfxEntry[] sfxList;

    [Header("Slider Settings (Opsional)")]
    public Slider bgmSlider;
    public Slider sfxSlider;

    Dictionary<SfxType, SfxEntry> lookup;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        lookup = new Dictionary<SfxType, SfxEntry>();
        if (sfxList != null)
            foreach (var e in sfxList) lookup[e.type] = e;

        // Volume musik dan SFX selalu mengikuti VolumeSettings
        VolumeSettings.OnChanged += ApplyVolumes;
        ApplyVolumes();
    }

    void OnDestroy()
    {
        if (Instance == this) VolumeSettings.OnChanged -= ApplyVolumes;
    }

    void Start()
    {
        if (Instance != this) return;

        if (bgmSlider != null)
        {
            bgmSlider.SetValueWithoutNotify(VolumeSettings.Bgm);
            bgmSlider.onValueChanged.AddListener(SetBGM);
        }
        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(VolumeSettings.Sfx);
            sfxSlider.onValueChanged.AddListener(SetSFX);
        }
    }

    void ApplyVolumes()
    {
        if (bgmSource != null) bgmSource.volume = VolumeSettings.Bgm;
        if (sfxSource != null) sfxSource.volume = VolumeSettings.Sfx;
    }

    // ============ CARA BARU: putar suara dari script mana pun ============
    //     AudioManager.Play(SfxType.Click);
    public static void Play(SfxType type)
    {
        if (Instance != null) Instance.PlayInternal(type);
    }

    void PlayInternal(SfxType type)
    {
        if (sfxSource == null || lookup == null) return;
        if (lookup.TryGetValue(type, out var e) && e.clip != null)
            sfxSource.PlayOneShot(e.clip, e.volume);
    }

    // Musik latar (diulang). Aman dipanggil berkali-kali dengan lagu yang sama.
    public static void PlayMusic(AudioClip clip)
    {
        if (Instance == null || clip == null || Instance.bgmSource == null) return;
        var src = Instance.bgmSource;
        if (src.clip == clip && src.isPlaying) return;

        src.clip = clip;
        src.loop = true;
        src.Play();
    }

    public static void StopMusic()
    {
        if (Instance != null && Instance.bgmSource != null) Instance.bgmSource.Stop();
    }

    // ============ FUNGSI LAMA (tetap ada, dipakai OpeningMenu dan lainnya) ============
    public float GetBGM() => VolumeSettings.Bgm;
    public float GetSFX() => VolumeSettings.Sfx;

    public void SetBGM(float nilai) => VolumeSettings.SetBgm(nilai);
    public void SetSFX(float nilai) => VolumeSettings.SetSfx(nilai);

    public void SetVolumeBGM(float nilai) => SetBGM(nilai);
    public void SetVolumeSFX(float nilai) => SetSFX(nilai);

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
            sfxSource.PlayOneShot(clip);
    }

    public void ToggleBGM()
    {
        SetBGM(GetBGM() > 0f ? 0f : 1f);
    }

    public void ToggleSFX()
    {
        SetSFX(GetSFX() > 0f ? 0f : 1f);
    }
}
