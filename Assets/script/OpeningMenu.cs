using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class OpeningMenu : MonoBehaviour
{
    [Header("Scene")]
    public string levelSelectSceneName = "MainMenu";   // scene pilih level

    [Header("Popup setting")]
    public GameObject settingsPopup;
    public Slider bgmSlider;
    public Slider sfxSlider;

    [Header("Suara klik popup (opsional)")]
    public AudioClip clickSfx;

    void Start()
    {
        ClickableButton2D.Blocked = false;
        settingsPopup.SetActive(false);

        if (AudioManager.Instance != null)
        {
            if (bgmSlider != null)
            {
                bgmSlider.value = AudioManager.Instance.GetBGM();
                bgmSlider.onValueChanged.AddListener(v => AudioManager.Instance.SetBGM(v));
            }
            if (sfxSlider != null)
            {
                sfxSlider.value = AudioManager.Instance.GetSFX();
                sfxSlider.onValueChanged.AddListener(v => AudioManager.Instance.SetSFX(v));
            }
        }
    }

    void Update()
    {
        // Escape menutup popup
        if (settingsPopup.activeSelf && Input.GetKeyDown(KeyCode.Escape))
            CloseSettings();
    }

    // ---- Dipanggil dari tombol (On Click) ----

    // Tombol Play -> pindah ke scene pilih level
    public void Play()
    {
        SceneManager.LoadScene(levelSelectSceneName);
    }

    // Tombol Setting -> munculkan popup
    public void OpenSettings()
    {
        settingsPopup.SetActive(true);
        ClickableButton2D.Blocked = true;
    }

    // Tombol Tutup di popup
    public void CloseSettings()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clickSfx);
        settingsPopup.SetActive(false);
        ClickableButton2D.Blocked = false;
    }

    // Tombol Exit -> keluar game
    public void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // berhenti Play di editor
#else
        Application.Quit();
#endif
    }
}
