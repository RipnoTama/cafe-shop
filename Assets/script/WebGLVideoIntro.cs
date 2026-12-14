using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.IO;

public class WebGLVideoIntro : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public string namaFileVideo = "intro.mp4";
    public string namaSceneTujuan = "MainMenu";
    
    [Header("Pengaturan Skip")]
    public bool bisaSkipDenganKlikAtauTombol = true;
    public float jedaSebelumBisaSkip = 1.0f; // Mencegah tidak sengaja kepencet di detik pertama

    private float waktuBerjalan = 0f;
    private bool sudahPindah = false;

    void Start()
    {
        if (videoPlayer == null)
            videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.url = Path.Combine(Application.streamingAssetsPath, namaFileVideo);
        videoPlayer.loopPointReached += OnVideoSelesai;
        
        // Tunggu video siap dimuat baru diputar
        videoPlayer.prepareCompleted += OnVideoSiap;
        videoPlayer.Prepare();
    }

    void OnVideoSiap(VideoPlayer vp)
    {
        vp.Play();
    }

    void Update()
    {
        waktuBerjalan += Time.deltaTime;

        // Cek jika pemain klik mouse, tap layar, atau tekan tombol keyboard apa saja
        if (bisaSkipDenganKlikAtauTombol && waktuBerjalan >= jedaSebelumBisaSkip)
        {
            if (Input.anyKeyDown || Input.GetMouseButtonDown(0))
            {
                PindahScene();
            }
        }
    }

    void OnVideoSelesai(VideoPlayer vp)
    {
        PindahScene();
    }

    // Fungsi public ini juga bisa dipanggil kalau kamu mau pakai UI Button khusus "Skip"
    public void PindahScene()
    {
        if (sudahPindah) return; // Memastikan LoadScene tidak terpanggil dua kali
        sudahPindah = true;

        videoPlayer.Stop();
        SceneManager.LoadScene(namaSceneTujuan);
    }
}