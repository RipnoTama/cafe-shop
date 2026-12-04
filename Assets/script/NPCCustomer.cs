using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class DrinkOption
{
    public string name;    // harus sama dengan nama resep: Espresso, Americano, Latte
    public Sprite icon;    // gambar minuman di balon (opsional)
}

public class NPCCustomer : MonoBehaviour
{
    public enum State { Walking, Queueing, Waiting, Leaving }

    [Header("Referensi")]
    public GameObject bubble;
    public TextMeshProUGUI orderText;
    public Image orderIcon;              // gambar minuman di balon (opsional)
    public SpriteRenderer body;

    [Header("Animasi (isi Animator ATAU gambar di bawah)")]
    public Animator animator;
    // Nama state: Idle, Walk, Order, Impatient, Wrong, Happy, Angry

    [Header("Gambar ekspresi (cadangan jika tanpa Animator)")]
    public Sprite idleSprite;
    public Sprite orderSprite;
    public Sprite impatientSprite;
    public Sprite wrongSprite;
    public Sprite happySprite;
    public Sprite angrySprite;
    [Range(0.05f, 0.9f)]
    public float impatientAt = 0.3f;

    [Header("Suara reaksi (opsional)")]
    public AudioClip happySfx;
    public AudioClip wrongSfx;
    public AudioClip angrySfx;

    [Header("Pengaturan")]
    public float moveSpeed = 2f;
    public float patienceTime = 30f;
    public bool artFacesRight = true;    // centang jika gambar aslinya menghadap kanan
    public DrinkOption[] menu = new DrinkOption[]
    {
        new DrinkOption { name = "Espresso" },
        new DrinkOption { name = "Americano" },
        new DrinkOption { name = "Latte" },
    };

    // Diisi oleh CustomerSpawner
    [HideInInspector] public Vector3 targetPos;
    [HideInInspector] public Vector3 exitPos;
    [HideInInspector] public bool isFront;
    [HideInInspector] public Action<NPCCustomer> onLeft;

    public State state = State.Walking;
    public string currentOrder;
    public float patienceLeft;

    bool hasOrdered;
    bool showingWrong;
    string currentAnim;

    void Start()
    {
        if (body == null) body = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();
        bubble.SetActive(false);
        patienceLeft = patienceTime;
        Face("Idle", idleSprite);
    }

    void Update()
    {
        switch (state)
        {
            case State.Walking:
            case State.Queueing:
                bool arrived = MoveTo(targetPos);
                state = arrived ? State.Queueing : State.Walking;
                if (!hasOrdered) Face(arrived ? "Idle" : "Walk", idleSprite);
                if (arrived && isFront && !hasOrdered) PlaceOrder();
                break;

            case State.Waiting:
                MoveTo(targetPos);
                patienceLeft -= Time.deltaTime;
                UpdateWaitingFace();
                if (patienceLeft <= 0f) Leave(false);
                break;

            case State.Leaving:
                if (MoveTo(exitPos)) Destroy(gameObject);
                break;
        }
    }

    bool MoveTo(Vector3 target)
    {
        float dx = target.x - transform.position.x;
        if (Mathf.Abs(dx) > 0.01f && body != null)
            body.flipX = artFacesRight ? dx < 0f : dx > 0f;   // hadap sesuai arah jalan

        transform.position = Vector3.MoveTowards(
            transform.position, target, moveSpeed * Time.deltaTime);
        return Vector3.Distance(transform.position, target) < 0.05f;
    }

    void PlaceOrder()
    {
        hasOrdered = true;

        DrinkOption pick = menu[UnityEngine.Random.Range(0, menu.Length)];
        currentOrder = pick.name;
        ShowOrderText();

        if (orderIcon != null)
        {
            orderIcon.sprite = pick.icon;
            orderIcon.gameObject.SetActive(pick.icon != null);
        }

        bubble.SetActive(true);
        state = State.Waiting;
        Face("Order", orderSprite);
    }

    void ShowOrderText() => orderText.text = "Satu " + currentOrder + ", ya!";

    void UpdateWaitingFace()
    {
        if (showingWrong) return;
        bool impatient = patienceLeft / patienceTime < impatientAt;
        Face(impatient ? "Impatient" : "Order",
             impatient ? impatientSprite : orderSprite);
    }

    // Dipanggil CustomerSpawner saat gelas diberikan. true = ada yang menerima
    public bool Serve(string servedItem)
    {
        if (state != State.Waiting) return false;

        if (servedItem == currentOrder)
        {
            Debug.Log("Pesanan benar! +uang");
            // GameManager.Instance.AddMoney(10);
            Leave(true);
        }
        else
        {
            orderText.text = "Bukan itu pesananku!";
            showingWrong = true;
            Face("Wrong", wrongSprite);
            PlaySfx(wrongSfx);
            CancelInvoke(nameof(EndWrong));
            Invoke(nameof(EndWrong), 1.5f);
        }
        return true;
    }

    void EndWrong()
    {
        showingWrong = false;
        if (state == State.Waiting) ShowOrderText();
    }

    void Leave(bool happy)
    {
        CancelInvoke(nameof(EndWrong));
        showingWrong = false;

        orderText.text = happy ? "Terima kasih!" : "Lama banget...";
        if (orderIcon != null) orderIcon.gameObject.SetActive(false);
        Face(happy ? "Happy" : "Angry", happy ? happySprite : angrySprite);
        PlaySfx(happy ? happySfx : angrySfx);

        Invoke(nameof(HideBubble), 1.5f);
        state = State.Leaving;
        onLeft?.Invoke(this);
    }

    void Face(string anim, Sprite fallback)
    {
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            if (currentAnim == anim) return;
            currentAnim = anim;
            animator.Play(anim);
        }
        else if (body != null && fallback != null)
        {
            body.sprite = fallback;
        }
    }

    void PlaySfx(AudioClip clip)
    {
       //if (clip != null && AudioManager.Instance != null)
        //    AudioManager.Instance.PlaySFX(clip);
    }

    void HideBubble() => bubble.SetActive(false);
}
