using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectMenu : MonoBehaviour
{
    [Header("Nama scene")]
    public string openingSceneName = "Opening";   // scene untuk tombol kembali

    void Start()
    {
        ClickableButton2D.Blocked = false;
        Time.timeScale = 1f;
    }

    void Update()
    {
        // Escape (PC) atau Back (Android) kembali ke opening
        if (Input.GetKeyDown(KeyCode.Escape)) Back();
    }

    // Dipanggil dari kotak level. Isi nama scene di kolom On Click, misalnya Level1
    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void Back()
    {
        SceneManager.LoadScene(openingSceneName);
    }
}
