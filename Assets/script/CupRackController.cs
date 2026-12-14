
using UnityEngine;

public class CupRackController : MonoBehaviour
{
    public GameObject cupPrefab;
    public Transform cupSpawnPoint;

    private GameObject currentCup;

    public bool HasCup
{
    get { return currentCup != null; }
}

    public void TakeCup()
    {
        // Cegah mengambil cangkir tambahan
        if (currentCup != null)
        {
            Debug.Log("Cangkir sudah tersedia!");
            return;
        }

        // Munculkan cangkir di mesin kopi
        currentCup = Instantiate(
            cupPrefab,
            cupSpawnPoint.position,
            cupSpawnPoint.rotation
        );

        AudioManager.Play(SfxType.CupSpawn);
        Debug.Log("Cangkir berhasil diambil!");
    }

    // Mendeteksi klik langsung pada gambar rak
    private void OnMouseDown()
    {
        TakeCup();
    }
}
