using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Pasang di panel/popup setting. Isi dua slider, selesai.
public class VolumeSliders : MonoBehaviour
{
    [Header("Slider")]
    public Slider bgmSlider;
    public Slider sfxSlider;

    [Header("Teks persen (opsional)")]
    public TextMeshProUGUI bgmValueText;
    public TextMeshProUGUI sfxValueText;

    [Header("Contoh suara saat slider SFX digeser (opsional)")]
    public AudioSource sfxPreview;   // AudioSource berisi satu suara klik, beri AudioChannel (Sfx)

    void Awake()
    {
        Setup(bgmSlider);
        Setup(sfxSlider);
        bgmSlider.onValueChanged.AddListener(OnBgmChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    // Dijalankan setiap popup dibuka, supaya posisi slider selalu sesuai volume tersimpan
    void OnEnable()
    {
        bgmSlider.SetValueWithoutNotify(VolumeSettings.Bgm);
        sfxSlider.SetValueWithoutNotify(VolumeSettings.Sfx);
        RefreshTexts();
    }

    void OnDisable()
    {
        VolumeSettings.Save();   // simpan ke penyimpanan saat popup ditutup
    }

    static void Setup(Slider s)
    {
        s.minValue = 0f;
        s.maxValue = 1f;
        s.wholeNumbers = false;
    }

    void OnBgmChanged(float v)
    {
        VolumeSettings.SetBgm(v);
        RefreshTexts();
    }

    void OnSfxChanged(float v)
    {
        VolumeSettings.SetSfx(v);
        RefreshTexts();
        if (sfxPreview != null && !sfxPreview.isPlaying) sfxPreview.Play();
    }

    void RefreshTexts()
    {
        if (bgmValueText != null) bgmValueText.text = Mathf.RoundToInt(VolumeSettings.Bgm * 100f) + "%";
        if (sfxValueText != null) sfxValueText.text = Mathf.RoundToInt(VolumeSettings.Sfx * 100f) + "%";
    }
}
