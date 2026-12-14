using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class TombolBack2D : MonoBehaviour
{
    [Header("Induk View yang Ditutup Saat Back Diklik")]
    public GameObject coffeMachineView;

    [Header("Aksi Tambahan Saat Diklik (Opsional)")]
    public UnityEvent onKlik;

    [Header("Warna Tombol")]
    public Color warnaNormal = Color.white;
    public Color warnaHover = new Color(0.9f, 0.9f, 0.9f, 1f);
    public Color warnaTekan = new Color(0.75f, 0.75f, 0.75f, 1f);

    [Header("Skala Tombol")]
    public float skalaHover = 1.05f;
    public float skalaTekan = 0.95f;

    private SpriteRenderer spriteRenderer;
    private Vector3 skalaAwal;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        skalaAwal = transform.localScale;
    }

    private void OnEnable()
    {
        if (spriteRenderer != null) spriteRenderer.color = warnaNormal;
        if (skalaAwal != Vector3.zero) transform.localScale = skalaAwal;
    }

    private void OnMouseEnter()
    {
        spriteRenderer.color = warnaHover;
        transform.localScale = skalaAwal * skalaHover;
    }

    private void OnMouseExit()
    {
        spriteRenderer.color = warnaNormal;
        transform.localScale = skalaAwal;
    }

    private void OnMouseDown()
    {
        spriteRenderer.color = warnaTekan;
        transform.localScale = skalaAwal * skalaTekan;
    }

    private void OnMouseUpAsButton()
    {
        spriteRenderer.color = warnaHover;
        transform.localScale = skalaAwal * skalaHover;

        AudioManager.Play(SfxType.Click);
        onKlik.Invoke();

        // Langsung tutup induknya (CoffeMachineView)
        if (coffeMachineView != null)
        {
            coffeMachineView.SetActive(false);
        }
    }
}