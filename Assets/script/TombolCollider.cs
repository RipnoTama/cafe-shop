using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class TombolCollider : MonoBehaviour
{
    public enum AksiTombol { NextLevel, RetryLevel, BackToMenu }
    public AksiTombol aksi;

    void OnMouseDown()
    {
        if (GameManager.Instance == null) return;

        AudioManager.Play(SfxType.Click);

        if (aksi == AksiTombol.NextLevel)
            GameManager.Instance.NextLevel();
        else if (aksi == AksiTombol.RetryLevel)
            GameManager.Instance.RetryLevel();
        else if (aksi == AksiTombol.BackToMenu)
            GameManager.Instance.BackToMenu();
    }
}