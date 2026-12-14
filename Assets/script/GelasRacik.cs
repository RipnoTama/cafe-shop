using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class GelasRacik : MonoBehaviour
{
    [Header("Tampilan Gelas di Mesin (CoffeMachineView)")]
    public Sprite spriteGelasKosong;
    public Sprite spriteGelasTerisi;
    public Sprite spriteGagal;

    [Header("Prefab Kopi Jadi (Tarik dari Folder Assets)")]
    public GameObject prefabEspresso;
    public GameObject prefabAmericano;
    public GameObject prefabLatte;

    [Header("Koneksi ke Objek Scene")]
    public CupRackController cupRack;          // Tarik objek Rak Gelas ke sini!
    public Transform cupSpawnPoint;            // Tarik CupSpawnPoint ke sini!
    public Transform mejaSajiPoint;            // Tarik MejaSajiPoint ke sini!
    public GameObject coffeMachineView;        // Tarik CoffeMachineView ke sini!
    public CustomerSpawner customerSpawner;    // BARU: Tarik objek CustomerSpawner ke sini!

    private SpriteRenderer spriteRenderer;
    private int jumlahKopi = 0;
    private int jumlahAir = 0;
    private int jumlahSusu = 0;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        ResetTakaran();
    }

    public void ResetTakaran()
    {
        jumlahKopi = 0;
        jumlahAir = 0;
        jumlahSusu = 0;
        if (spriteRenderer != null && spriteGelasKosong != null)
        {
            spriteRenderer.sprite = spriteGelasKosong;
        }
    }

    public void TambahBahan(string namaBahan)
    {
        if (namaBahan == "Kopi") jumlahKopi++;
        else if (namaBahan == "Air") jumlahAir++;
        else if (namaBahan == "Susu") jumlahSusu++;

        Debug.Log($"Takaran sekarang -> Kopi: {jumlahKopi}, Air: {jumlahAir}, Susu: {jumlahSusu}");

        if (spriteRenderer != null && spriteGelasTerisi != null)
        {
            spriteRenderer.sprite = spriteGelasTerisi;
        }
    }

    public void CombineMinuman()
    {
        GameObject hasilPrefab = null;
        string namaMinuman = "";

        // Cek 3 Resep
        if (jumlahKopi == 1 && jumlahAir == 1 && jumlahSusu == 0)
        {
            hasilPrefab = prefabEspresso;
            namaMinuman = "Espresso";
        }
        else if (jumlahKopi == 1 && jumlahAir == 2 && jumlahSusu == 0)
        {
            hasilPrefab = prefabAmericano;
            namaMinuman = "Americano";
        }
        else if (jumlahKopi == 1 && jumlahSusu == 1 && jumlahAir == 0)
        {
            hasilPrefab = prefabLatte;
            namaMinuman = "Latte";
        }
        else
        {
            // Salah takaran: ubah sprite gagal dan reset takaran supaya bisa ulang
            if (spriteRenderer != null && spriteGagal != null)
                spriteRenderer.sprite = spriteGagal;

            jumlahKopi = 0;
            jumlahAir = 0;
            jumlahSusu = 0;
            AudioManager.Play(SfxType.DrinkFail);
            Debug.Log("Takaran salah! Coba racik ulang.");
            return;
        }

        AudioManager.Play(SfxType.DrinkReady);

        // 1. Munculkan kopi jadi di depan meja & simpan referensinya
        GameObject kopiJadi = null;
        if (hasilPrefab != null && mejaSajiPoint != null)
        {
            kopiJadi = Instantiate(hasilPrefab, mejaSajiPoint.position, Quaternion.identity);
        }

        // 2. Kabari CustomerSpawner supaya kopi diambil otomatis dalam 1 detik
        if (customerSpawner != null && kopiJadi != null)
        {
            customerSpawner.SajikanKeDepanOtomatis(namaMinuman, kopiJadi);
        }

        // 3. Hapus gelas yang sedang nangkring di CupSpawnPoint
        HapusGelasDiMesin();

        // 4. Tutup tampilan mesin kopi
        if (coffeMachineView != null)
        {
            coffeMachineView.SetActive(false);
        }
    }

    private void HapusGelasDiMesin()
    {
        if (cupRack == null || cupRack.cupPrefab == null || cupSpawnPoint == null) return;

        string namaClone = cupRack.cupPrefab.name + "(Clone)";
        GameObject[] semuaObjek = FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        foreach (GameObject obj in semuaObjek)
        {
            if (obj.name == namaClone && Vector2.Distance(obj.transform.position, cupSpawnPoint.position) < 0.2f)
            {
                Destroy(obj);
                break;
            }
        }
    }
}