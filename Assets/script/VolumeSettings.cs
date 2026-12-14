using System;
using UnityEngine;

// Pusat pengaturan volume. Dibaca dan diubah dari script mana pun, tanpa objek di scene.
// Memakai nama penyimpanan yang sama dengan AudioManager lama ("VolBGM" / "VolSFX"),
// jadi volume yang pernah disimpan pemain tetap terbaca.
public static class VolumeSettings
{
    const string BgmKey = "VolBGM";
    const string SfxKey = "VolSFX";

    public static event Action OnChanged;

    static bool loaded;
    static float bgm = 1f;
    static float sfx = 1f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState()
    {
        loaded = false;
        OnChanged = null;
    }

    static void Load()
    {
        if (loaded) return;
        bgm = PlayerPrefs.GetFloat(BgmKey, 1f);
        sfx = PlayerPrefs.GetFloat(SfxKey, 1f);
        loaded = true;
    }

    public static float Bgm { get { Load(); return bgm; } }   // 0 - 1
    public static float Sfx { get { Load(); return sfx; } }   // 0 - 1

    public static void SetBgm(float v)
    {
        Load();
        bgm = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(BgmKey, bgm);
        OnChanged?.Invoke();
    }

    public static void SetSfx(float v)
    {
        Load();
        sfx = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat(SfxKey, sfx);
        OnChanged?.Invoke();
    }

    public static void Save() { PlayerPrefs.Save(); }
}
