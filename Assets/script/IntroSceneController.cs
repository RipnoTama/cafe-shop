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