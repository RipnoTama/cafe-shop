using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(VideoPlayer))]
public class IntroSceneController : MonoBehaviour
{
    public string namaSceneMenu = "MainMenu";
    VideoPlayer vp;
    float waktuMulai;

    void Awake()
    {
        vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += PindahKeMenu;
    }

    void Start()
    {
        waktuMulai = Time.time;
        vp.prepareCompleted += OnPrepared;
        vp.Prepare();
    }

    void OnPrepared(VideoPlayer source)
    {
        // Suara video mengikuti volume musik di setting.
        // (Jika Audio Output Mode video = Audio Source, pasang AudioChannel bertipe Music di AudioSource itu.)
        if (vp.audioOutputMode == VideoAudioOutputMode.Direct)
        {
            for (ushort i = 0; i < vp.audioTrackCount; i++)
                vp.SetDirectAudioVolume(i, VolumeSettings.Bgm);
        }

        waktuMulai = Time.time;
        vp.Play();
    }

    void Update()
    {
        // Tap / klik di mana saja untuk skip setelah 0.5 detik
        if (Time.time - waktuMulai > 0.5f && Input.GetMouseButtonDown(0))
        {
            PindahKeMenu(vp);
        }
    }

    void PindahKeMenu(VideoPlayer source)
    {
        SceneManager.LoadScene(namaSceneMenu);
    }
}