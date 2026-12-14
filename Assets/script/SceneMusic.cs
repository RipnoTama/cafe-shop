using UnityEngine;

// Taruh di tiap scene untuk menentukan musik latarnya.
// Contoh: scene Opening dan MainMenu pakai musik santai, Level1 dan Level2 pakai musik bermain.
public class SceneMusic : MonoBehaviour
{
    public AudioClip music;

    void Start()
    {
        AudioManager.PlayMusic(music);
    }
}
