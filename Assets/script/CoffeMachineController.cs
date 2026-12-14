using UnityEngine;

public class CoffeeMachineController : MonoBehaviour
{
    public CupRackController cupRack;
    public GameObject coffeeMachineView;

    private void OnMouseDown()
    {
        Debug.Log("Mesin kopi diklik!");

        if (cupRack == null)
        {
            Debug.Log("Cup Rack belum terhubung!");
            return;
        }

        if (!cupRack.HasCup)
        {
            Debug.Log("Cangkir belum tersedia!");
            return;
        }

        if (coffeeMachineView == null)
        {
            Debug.Log("CoffeeMachineView belum terhubung!");
            return;
        }

        coffeeMachineView.SetActive(true);
        AudioManager.Play(SfxType.Click);
        Debug.Log("CoffeeMachineView berhasil dibuka!");
    }
}