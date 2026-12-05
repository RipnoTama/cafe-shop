using UnityEngine;

[RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class TombolCombine2D : MonoBehaviour
{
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
        if (gelasTujuan != null)
        {
            gelasTujuan.CombineMinuman();
        }
    }
}