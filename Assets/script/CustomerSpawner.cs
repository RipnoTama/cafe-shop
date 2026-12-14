using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Referensi")]
    public NPCCustomer[] customerPrefabs; // Isi dengan 3 prefab karakter NPC
    public Transform spawnPoint;          // tempat NPC muncul (pintu masuk)
    public Transform counterPoint;        // posisi antrean paling depan
    public Transform exitPoint;

    [Header("Pengaturan")]
    public Vector2 queueSpacing = new Vector2(-1.2f, 0f); // arah antrean ke belakang
    public float spawnInterval = 8f;
    public int maxQueue = 4; // batas maksimal seluruh NPC aktif

    readonly List<NPCCustomer> queue = new List<NPCCustomer>();
    readonly List<NPCCustomer> activeCustomers = new List<NPCCustomer>();

    float timer;

    void Start()
    {
        timer = spawnInterval; // pelanggan pertama langsung muncul
    }

    void Update()
    {
        // Hapus referensi NPC yang sudah dihancurkan dari daftar aktif.
        activeCustomers.RemoveAll(npc => npc == null);

        // Interval spawn tetap mengikuti pengaturan awal.
        timer += Time.deltaTime;

        // Hitung juga NPC yang sedang berjalan keluar.
        if (timer >= spawnInterval && activeCustomers.Count < maxQueue)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        // Pastikan daftar prefab sudah diisi.
        if (customerPrefabs == null || customerPrefabs.Length == 0)
        {
            Debug.LogWarning("CustomerSpawner: Isi Customer Prefabs dengan prefab NPC.");
            return;
        }

        // Pilih salah satu prefab secara acak.
        NPCCustomer selectedPrefab =
            customerPrefabs[Random.Range(0, customerPrefabs.Length)];

        if (selectedPrefab == null)
        {
            Debug.LogWarning("CustomerSpawner: Ada slot prefab NPC yang masih kosong.");
            return;
        }

        var npc = Instantiate(selectedPrefab, spawnPoint.position, Quaternion.identity);

        AudioManager.Play(SfxType.CustomerArrive);

        npc.exitPos = exitPoint.position;
        npc.onLeft = OnCustomerLeft;

        queue.Add(npc);
        activeCustomers.Add(npc);

        RefreshQueue();
    }

    void OnCustomerLeft(NPCCustomer npc)
    {
        // NPC dikeluarkan dari antrean saat mulai pergi,
        // tetapi tetap dihitung aktif sampai benar-benar dihancurkan.
        queue.Remove(npc);
        RefreshQueue();
    }

    void RefreshQueue()
    {
        for (int i = 0; i < queue.Count; i++)
        {
            if (queue[i] == null)
                continue;

            queue[i].targetPos = counterPoint.position + (Vector3)(queueSpacing * i);
            queue[i].isFront = (i == 0);
        }
    }

    // Dipanggil player/UI: layani pelanggan paling depan.
    public bool ServeFront(string item)
    {
        if (queue.Count == 0)
            return false;

        return queue[0].Serve(item);
    }

    // Dipanggil GelasRacik.cs: ambil kopi otomatis setelah 1 detik
    public void SajikanKeDepanOtomatis(string namaMinuman, GameObject kopiJadi)
    {
        StartCoroutine(ProsesSajiOtomatis(namaMinuman, kopiJadi));
    }

    IEnumerator ProsesSajiOtomatis(string namaMinuman, GameObject kopiJadi)
    {
        yield return new WaitForSeconds(1f);

        ServeFront(namaMinuman);

        if (kopiJadi != null)
        {
            Destroy(kopiJadi);
        }
    }
}
