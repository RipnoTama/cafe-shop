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
    public CupRackController cupRack;      // Tarik objek Rak Gelas ke sini!
    public Transform cupSpawnPoint;        // Tarik CupSpawnPoint ke sini!
    public Transform mejaSajiPoint;        // Tarik MejaSajiPoint ke sini!
    public GameObject coffeMachineView;    // Tarik CoffeMachineView ke sini!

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

        // Cek 3 Resep
        if (jumlahKopi == 1 && jumlahAir == 1 && jumlahSusu == 0)
        {
            hasilPrefab = prefabEspresso;
            Debug.Log("Berhasil bikin Espresso!");
        }
        else if (jumlahKopi == 1 && jumlahAir == 2 && jumlahSusu == 0)
        {
            hasilPrefab = prefabAmericano;
            Debug.Log("Berhasil bikin Americano!");
        }
        else if (jumlahKopi == 1 && jumlahSusu == 1 && jumlahAir == 0)
        {
            hasilPrefab = prefabLatte;
            Debug.Log("Berhasil bikin Latte!");
        }
        else
        {
            // Salah takaran: ubah sprite gagal dan reset takaran supaya bisa ulang
            if (spriteRenderer != null && spriteGagal != null)
                spriteRenderer.sprite = spriteGagal;

            jumlahKopi = 0;
            jumlahAir = 0;
            jumlahSusu = 0;
            Debug.Log("Takaran salah! Coba racik ulang.");
            return;
        }

        // 1. Munculkan kopi jadi di depan meja
        if (hasilPrefab != null && mejaSajiPoint != null)
        {
            Instantiate(hasilPrefab, mejaSajiPoint.position, Quaternion.identity);
        }

        // 2. Hapus gelas yang sedang nangkring di CupSpawnPoint
        HapusGelasDiMesin();

        // 3. Tutup tampilan mesin kopi
        if (coffeMachineView != null)
        {
            coffeMachineView.SetActive(false);
        }
    }

    private void HapusGelasDiMesin()
    {
        if (cupRack == null || cupRack.cupPrefab == null || cupSpawnPoint == null) return;

        // Cari semua objek di scene yang punya nama dari cupPrefab (biasanya "NamaPrefab(Clone)")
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