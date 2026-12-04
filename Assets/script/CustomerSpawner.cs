using System.Collections.Generic;
using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Referensi")]
    public NPCCustomer customerPrefab;
    public Transform spawnPoint;     // tempat NPC muncul (pintu masuk)
    public Transform counterPoint;   // posisi antrean paling depan
    public Transform exitPoint;

    [Header("Pengaturan")]
    public Vector2 queueSpacing = new Vector2(-1.2f, 0f); // arah antrean ke belakang
    public float spawnInterval = 8f;
    public int maxQueue = 4;

    readonly List<NPCCustomer> queue = new List<NPCCustomer>();
    float timer;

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
        var npc = Instantiate(customerPrefab, spawnPoint.position, Quaternion.identity);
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

    // Dipanggil player/UI: layani pelanggan paling depan
    public bool ServeFront(string item)
    {
        if (queue.Count == 0) return false;
        return queue[0].Serve(item);
    }
}
