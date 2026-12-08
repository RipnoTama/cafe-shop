using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class VideoIntroSkip : MonoBehaviour
{
    VideoPlayer vp;
    float waktuMulai = 0f;

    void Awake()
    {
        vp = GetComponent<VideoPlayer>();
        vp.loopPointReached += SelesaiVideo;
    }

    void OnEnable()
    {
        waktuMulai = Time.time;
        if (vp != null) vp.Play();
    }

    void Update()
    {
        // Beri jeda 0.5 detik setelah Play dimulai supaya klik tombol Play tidak langsung men-skip video
        if (Time.time - waktuMulai > 0.5f && Input.GetMouseButtonDown(0))
        {
            SelesaiVideo(vp);
        }
    }

    void SelesaiVideo(VideoPlayer source)
    {
        gameObject.SetActive(false);
    }
}