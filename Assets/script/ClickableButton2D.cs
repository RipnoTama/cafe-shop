using UnityEngine;
using UnityEngine.Events;

// Tombol berupa sprite dengan Box Collider 2D (bukan tombol UI)
[RequireComponent(typeof(BoxCollider2D))]
public class ClickableButton2D : MonoBehaviour
{
    // true saat popup terbuka, supaya tombol di belakangnya tidak bisa diklik
    public static bool Blocked;

    [Header("Efek tombol")]
    public float hoverScale = 1.1f;   // membesar saat mouse di atas tombol
    public float pressScale = 0.92f;  // mengecil saat ditekan
    public float smooth = 12f;

    [Header("Suara klik (opsional)")]
    public AudioClip clickSfx;

    [Header("Saat diklik")]
    public UnityEvent onClick;

    Vector3 baseScale;
    Vector3 targetScale;

    void Awake()
    {
        baseScale = transform.localScale;
        targetScale = baseScale;
    }

    void Update()
    {
        float t = Mathf.Clamp01(Time.unscaledDeltaTime * smooth);
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, t);
    }

    void OnMouseEnter() { if (!Blocked) targetScale = baseScale * hoverScale; }
    void OnMouseExit()  { targetScale = baseScale; }
    void OnMouseDown()  { if (!Blocked) targetScale = baseScale * pressScale; }

    // Terpanggil saat mouse dilepas di atas tombol yang sama (klik sah)
    void OnMouseUpAsButton()
    {
        targetScale = baseScale * hoverScale;
        if (Blocked) return;

        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clickSfx);
        onClick.Invoke();
    }

    void OnDisable()
    {
        transform.localScale = baseScale;
    }
}
