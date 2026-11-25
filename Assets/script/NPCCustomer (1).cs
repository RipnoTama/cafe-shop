using System;
using UnityEngine;
using TMPro;

public class NPCCustomer : MonoBehaviour
{
    public enum State { Walking, Queueing, Waiting, Leaving }

    [Header("Referensi")]
    public GameObject bubble;
    public TextMeshProUGUI orderText;

    [Header("Pengaturan")]
    public float moveSpeed = 2f;
    public float patienceTime = 30f;
    public string[] menu = { "Espresso", "Latte", "Cappuccino", "Americano" };

    // Diisi oleh CustomerSpawner
    [HideInInspector] public Vector3 targetPos;
    [HideInInspector] public Vector3 exitPos;
    [HideInInspector] public bool isFront;
    [HideInInspector] public Action<NPCCustomer> onLeft;

    public State state = State.Walking;
    public string currentOrder;
    float patienceLeft;
    bool hasOrdered;

    void Start()
    {
        bubble.SetActive(false);
        patienceLeft = patienceTime;
    }

    void Update()
    {
        switch (state)
        {
            case State.Walking:
            case State.Queueing:
                bool arrived = MoveTo(targetPos);
                state = arrived ? State.Queueing : State.Walking;
                if (arrived && isFront && !hasOrdered) PlaceOrder();
                break;

            case State.Waiting:
                MoveTo(targetPos);
                patienceLeft -= Time.deltaTime;
                if (patienceLeft <= 0f) Leave(false);
                break;

            case State.Leaving:
                if (MoveTo(exitPos)) Destroy(gameObject);
                break;
        }
    }

    bool MoveTo(Vector3 target)
    {
        transform.position = Vector3.MoveTowards(
            transform.position, target, moveSpeed * Time.deltaTime);
        return Vector3.Distance(transform.position, target) < 0.05f;
    }

    void PlaceOrder()
    {
        hasOrdered = true;
        currentOrder = menu[UnityEngine.Random.Range(0, menu.Length)];
        orderText.text = "Satu " + currentOrder + ", ya!";
        bubble.SetActive(true);
        state = State.Waiting;
    }

    public void Serve(string servedItem)
    {
        if (state != State.Waiting) return;

        if (servedItem == currentOrder)
        {
            Debug.Log("Pesanan benar! +uang");
            // GameManager.Instance.AddMoney(10);
            Leave(true);
        }
        else
        {
            orderText.text = "Bukan itu pesananku!";
        }
    }

    void Leave(bool happy)
    {
        orderText.text = happy ? "Terima kasih!" : "Lama banget...";
        Invoke(nameof(HideBubble), 1.5f);
        state = State.Leaving;
        onLeft?.Invoke(this);   // beri tahu spawner agar antrean maju
    }

    void HideBubble() => bubble.SetActive(false);
}
