using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class BukaView2D : MonoBehaviour
{
    [Header("View yang Akan Dimunculkan Saat Objek Ini Diklik")]
    public GameObject targetView;

    private void OnMouseUpAsButton()
    {
        if (targetView != null)
        {
            targetView.SetActive(true);
        }
    }
}