using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class TombolStartSimple : MonoBehaviour
{
    public string namaSceneGameplay = "Level";
    Collider2D col;

    void Awake()
    {
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 posisiKlik = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (col.OverlapPoint(posisiKlik))
            {
                AudioManager.Play(SfxType.Click);
                GameManager.levelTerpilih = 0;
                SceneManager.LoadScene(namaSceneGameplay);
            }
        }
    }
}