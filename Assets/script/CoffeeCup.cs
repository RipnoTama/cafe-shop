using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum Ingredient { Coffee, Milk, Water }

// Pasang di Empty GameObject "CoffeeSystem" (BUKAN di gelas)
public class CoffeeCup : MonoBehaviour
{
    [Header("Gelas di meja (tatakan)")]
    public GameObject tableCup;          // gambar gelas di tengah tatakan
    public Image[] tableLayers;          // Layer1..Layer3 di gelas meja

    [Header("Panel mesin kopi")]
    public GameObject machinePanel;
    public Image[] panelLayers;          // Layer1..Layer3 di gelas panel (Wadah)

    [Header("Lainnya")]
    public TextMeshProUGUI infoText;
    public CustomerSpawner spawner;
    //public AudioClip clickSfx;
    public float fillTime = 0.8f;        // lama animasi cangkir terisi

    [Header("Warna bahan")]
    public Color coffeeColor = new Color(0.25f, 0.13f, 0.05f);
    public Color milkColor   = new Color(0.98f, 0.90f, 0.75f);
    public Color waterColor  = new Color(0.60f, 0.80f, 0.95f);

    readonly List<Ingredient> contents = new List<Ingredient>();
    readonly List<Color> colors = new List<Color>();
    bool hasCup, filling;

    // Resep (urutan penting). Nama harus sama dengan menu di NPCCustomer.
    static readonly Dictionary<string, Ingredient[]> recipes =
        new Dictionary<string, Ingredient[]>
    {
        { "Espresso",  new[] { Ingredient.Coffee } },
        { "Americano", new[] { Ingredient.Coffee, Ingredient.Water } },
        { "Latte",     new[] { Ingredient.Coffee, Ingredient.Milk } },
    };

    static string NameOf(Ingredient i)
    {
        switch (i)
        {
            case Ingredient.Coffee: return "Kopi";
            case Ingredient.Milk:   return "Susu";
            default:                return "Air";
        }
    }

    int Capacity => tableLayers.Length;

    void Start()
    {
        tableCup.SetActive(false);
        machinePanel.SetActive(false);
        Hint("Klik rak gelas untuk mengambil gelas");
    }

    // ================= Dipanggil dari tombol (On Click) =================

    // 1. Klik rak gelas
    public void Spawn()
    {
        Click();
        if (hasCup) { Hint("Gelas sudah ada di tatakan"); return; }

        hasCup = true;
        contents.Clear();
        colors.Clear();
        tableCup.SetActive(true);
        Refresh();
        StartCoroutine(Pop(tableCup.transform));
        Hint("Klik mesin kopi untuk membuat kopi");
    }

    // 2. Klik mesin kopi
    public void OpenMachine()
    {
        Click();
        if (!hasCup) { Hint("Ambil gelas dulu di rak gelas"); return; }
        machinePanel.SetActive(true);
        UpdateInfo();
    }

    public void CloseMachine()
    {
        Click();
        machinePanel.SetActive(false);
        if (hasCup && contents.Count > 0) Hint("Klik gelas untuk memberikan ke pelanggan");
    }

    // 3. Klik ikon bahan di panel
    public void AddCoffee() => Add(Ingredient.Coffee, coffeeColor);
    public void AddMilk()   => Add(Ingredient.Milk, milkColor);
    public void AddWater()  => Add(Ingredient.Water, waterColor);

    // Tombol "Buang" di panel
    public void Discard()
    {
        Click();
        ResetCup();
        machinePanel.SetActive(false);
        Hint("Gelas dibuang. Ambil gelas baru di rak");
    }

    // 4. Klik gelas di tatakan -> berikan ke pelanggan
    public void Serve()
    {
        if (!hasCup || filling) return;
        if (contents.Count == 0) { Hint("Gelas masih kosong"); return; }

        Click();
        if (!spawner.ServeFront(Identify() ?? "Gagal"))
        {
            Hint("Belum ada pelanggan yang menunggu");
            return;
        }
        ResetCup();
        Hint("Klik rak gelas untuk pesanan berikutnya");
    }

    // ================= Logika =================

    void Add(Ingredient type, Color color)
    {
        if (!hasCup || filling) return;
        Click();

        if (contents.Count >= Capacity)            { Hint("Gelas sudah penuh"); return; }
        if (type == Ingredient.Coffee && contents.Count > 0)
                                                   { Hint("Kopi sudah dimasukkan"); return; }
        if (type != Ingredient.Coffee && contents.Count == 0)
                                                   { Hint("Mulai dari kopi dulu"); return; }

        int index = contents.Count;
        contents.Add(type);
        colors.Add(color);
        StartCoroutine(FillRoutine(index, color));
    }

    // Animasi cangkir terisi perlahan dari bawah
    IEnumerator FillRoutine(int index, Color c)
    {
        filling = true;
        for (float t = 0f; t < 1f; t += Time.deltaTime / fillTime)
        {
            SetLayer(index, true, c, t);
            yield return null;
        }
        SetLayer(index, true, c, 1f);
        filling = false;
        UpdateInfo();
    }

    // Gelas muncul dengan efek membesar
    IEnumerator Pop(Transform target)
    {
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.25f)
        {
            target.localScale = Vector3.one * Mathf.Lerp(0.4f, 1f, t);
            yield return null;
        }
        target.localScale = Vector3.one;
    }

    void ResetCup()
    {
        StopAllCoroutines();
        filling = false;
        hasCup = false;
        contents.Clear();
        colors.Clear();
        tableCup.transform.localScale = Vector3.one;
        tableCup.SetActive(false);
        Refresh();
    }

    string Identify()
    {
        foreach (var r in recipes)
            if (Matches(r.Value)) return r.Key;
        return null;
    }

    bool Matches(Ingredient[] recipe)
    {
        if (recipe.Length != contents.Count) return false;
        for (int i = 0; i < recipe.Length; i++)
            if (recipe[i] != contents[i]) return false;
        return true;
    }

    void Refresh()
    {
        for (int i = 0; i < Capacity; i++)
        {
            bool filled = i < contents.Count;
            SetLayer(i, filled, filled ? colors[i] : Color.white, filled ? 1f : 0f);
        }
    }

    void SetLayer(int i, bool active, Color c, float fill)
    {
        Apply(tableLayers, i, active, c, fill);
        Apply(panelLayers, i, active, c, fill);
    }

    static void Apply(Image[] arr, int i, bool active, Color c, float fill)
    {
        if (arr == null || i >= arr.Length || arr[i] == null) return;
        arr[i].gameObject.SetActive(active);
        arr[i].color = c;
        arr[i].rectTransform.localScale = new Vector3(1f, fill, 1f);
    }

    void UpdateInfo()
    {
        if (contents.Count == 0) { Hint("Pilih bahan sesuai pesanan"); return; }

        var names = new List<string>();
        foreach (var c in contents) names.Add(NameOf(c));
        Hint(string.Join(" + ", names) + " = " + (Identify() ?? "?"));
    }

    void Hint(string msg) { if (infoText) infoText.text = msg; }

    void Click()
    {
       // if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(clickSfx);
    }
}
