using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Referensi 3 Karakter NPC")]
    public NPCCustomer[] customerPrefabs; // Isi Size = 3 di Inspector!
    public Transform spawnPoint;          // tempat NPC muncul (pintu masuk)
    public Transform counterPoint;        // posisi antrean paling depan
    public Transform exitPoint;

    [Header("Pengaturan")]
    public Vector2 queueSpacing = new Vector2(-1.2f, 0f); // arah antrean ke belakang
    public float spawnInterval = 8f;
    public int maxQueue = 4;

    readonly List<NPCCustomer> queue = new List<NPCCustomer>();
    float timer;

    void Start()
    {
        // Langsung munculkan 1 NPC pertama saat game mulai (opsional, hapus jika ingin nunggu interval)
        if (customerPrefabs != null && customerPrefabs.Length > 0)
        {
            Spawn();
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval && queue.Count < maxQueue)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        if (customerPrefabs == null || customerPrefabs.Length == 0) return;

        // Pilih acak 1 dari 3 prefab NPC
        NPCCustomer terpilih = customerPrefabs[Random.Range(0, customerPrefabs.Length)];
        var npc = Instantiate(terpilih, spawnPoint.position, Quaternion.identity);
        npc.exitPos = exitPoint.position;
        npc.onLeft = OnCustomerLeft;
        queue.Add(npc);
        RefreshQueue();
    }

    void OnCustomerLeft(NPCCustomer npc)
    {
        queue.Remove(npc);
        RefreshQueue();
    }

    void RefreshQueue()
    {
        for (int i = 0; i < queue.Count; i++)
        {
            queue[i].targetPos = counterPoint.position + (Vector3)(queueSpacing * i);
            queue[i].isFront = (i == 0);
        }
    }

    // Dipanggil oleh GelasRacik saat kopi muncul di meja saji
    public void SajikanKeDepanOtomatis(string namaMinuman, GameObject objekKopiDiMeja)
    {
        StartCoroutine(ProsesAmbilKopi(namaMinuman, objekKopiDiMeja));
    }

    IEnumerator ProsesAmbilKopi(string namaMinuman, GameObject objekKopiDiMeja)
    {
        // Tunggu 1 detik sesuai permintaan
        yield return new WaitForSeconds(1f);

        // Kalau ada pelanggan paling depan yang sedang menunggu pesanan
        if (queue.Count > 0 && queue[0].state == NPCCustomer.State.Waiting)
        {
            // Hapus kopi dari MejaSajiPoint (diambil NPC)
            if (objekKopiDiMeja != null)
            {
                Destroy(objekKopiDiMeja);
            }

            // Serahkan minuman ke NPC (otomatis cek benar/salah & jalan pergi)
            queue[0].Serve(namaMinuman);
        }
    }

    // Tetap dipertahankan agar kompatibel jika dipanggil skrip lain
    public bool ServeFront(string item)
    {
        if (queue.Count == 0) return false;
        return queue[0].Serve(item);
    }
}