using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class DrinkOption
{
    public string name;    // harus sama dengan nama resep: Espresso, Americano, Latte
    public Sprite icon;    // gambar minuman di balon
}

public class NPCCustomer : MonoBehaviour
{
    public enum State { Walking, Queueing, Waiting, Leaving }

    [Header("Referensi")]
    public GameObject bubble;
    public GameObject orderIcon;         // Otomatis terisi saat game mulai!
    public SpriteRenderer body;

    [Header("Animasi (isi Animator ATAU gambar di bawah)")]
    public Animator animator;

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
    public bool artFacesRight = true;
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
    string currentAnim;

    void Start()
    {
        if (body == null) body = GetComponentInChildren<SpriteRenderer>();
        if (animator == null) animator = GetComponent<Animator>();

        // Otomatis mencari objek OrderIcon di dalam Canvas/bubble tanpa perlu drag-and-drop!
        if (orderIcon == null)
        {
            Transform found = transform.Find("Canvas/bubble/OrderIcon");
            if (found != null) orderIcon = found.gameObject;
        }

        if (bubble != null) bubble.SetActive(false);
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
            body.flipX = artFacesRight ? dx < 0f : dx > 0f;

        transform.position = Vector3.MoveTowards(
            transform.position, target, moveSpeed * Time.deltaTime);
        return Vector3.Distance(transform.position, target) < 0.05f;
    }

    void PlaceOrder()
    {
        hasOrdered = true;

        DrinkOption pick = menu[UnityEngine.Random.Range(0, menu.Length)];
        currentOrder = pick.name;

        if (orderIcon != null)
        {
            Image uiImg = orderIcon.GetComponent<Image>();
            SpriteRenderer sr = orderIcon.GetComponent<SpriteRenderer>();

            if (uiImg != null) uiImg.sprite = pick.icon;
            else if (sr != null) sr.sprite = pick.icon;

            orderIcon.SetActive(pick.icon != null);
        }

        if (bubble != null) bubble.SetActive(true);
        state = State.Waiting;
        Face("Order", orderSprite);
    }

    void UpdateWaitingFace()
    {
        bool impatient = patienceLeft / patienceTime < impatientAt;
        Face(impatient ? "Impatient" : "Order",
             impatient ? impatientSprite : orderSprite);
    }

    public bool Serve(string servedItem)
    {
        if (state != State.Waiting) return false;

        if (servedItem == currentOrder)
        {
            Debug.Log("Pesanan benar!");
            if (GameManager.Instance != null) GameManager.Instance.AddOrderCompleted();
            Leave(true);
        }
        else
        {
            Debug.Log("Pesanan salah! NPC marah dan pergi.");
            Leave(false);
        }
        return true;
    }

    void Leave(bool happy)
    {
        if (bubble != null) bubble.SetActive(false);
        Face(happy ? "Happy" : "Angry", happy ? happySprite : angrySprite);
        PlaySfx(happy ? happySfx : angrySfx);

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
        if (clip != null && AudioManager.Instance != null)
           AudioManager.Instance.PlaySFX(clip);
    }
}