using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource bgmSource;   // untuk musik latar
    public AudioSource sfxSource;   // untuk efek suara

    const string BGM_KEY = "bgmVolume";
    const string SFX_KEY = "sfxVolume";

    void Awake()
    {
        // Cegah ada dua AudioManager saat pindah scene
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        bgmSource.volume = PlayerPrefs.GetFloat(BGM_KEY, 0.7f);
        sfxSource.volume = PlayerPrefs.GetFloat(SFX_KEY, 1f);
    }

    public float GetBGM() => bgmSource.volume;
    public float GetSFX() => sfxSource.volume;

    public void SetBGM(float v)
    {
        bgmSource.volume = v;
        PlayerPrefs.SetFloat(BGM_KEY, v);
    }

    public void SetSFX(float v)
    {
        sfxSource.volume = v;
        PlayerPrefs.SetFloat(SFX_KEY, v);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null) sfxSource.PlayOneShot(clip);
    }
}
