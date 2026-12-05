using UnityEngine;

public class ClickDiagnostic : MonoBehaviour
{
    void Awake()
    {
        Debug.Log("[Diag] Awake: " + gameObject.name + " aktif, komponen enabled: " + enabled);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Collider2D[] hits = Physics2D.OverlapPointAll(world);

            Debug.Log("[Diag] Klik di: " + world);
            foreach (var h in hits)
            {
                Debug.Log("[Diag] Kena: " + h.gameObject.name);
            }
        }
    }
}