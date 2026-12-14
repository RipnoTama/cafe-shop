using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class TombolBahan2D : MonoBehaviour
{
    [Header("Isi Persis: Kopi / Air / Susu")]
    public string namaBahan;

    [Header("Tarik Objek Gelas ke Sini")]
    public GelasRacik gelasTujuan;

    private Vector3 skalaAwal;

    private void Awake()
    {
        skalaAwal = transform.localScale;
    }

    private void OnMouseDown()
    {
        transform.localScale = skalaAwal * 0.92f;
    }

    private void OnMouseUpAsButton()
    {
        transform.localScale = skalaAwal;
        AudioManager.Play(SfxType.AddIngredient);
        if (gelasTujuan != null)
        {
            gelasTujuan.TambahBahan(namaBahan);
        }
    }
}