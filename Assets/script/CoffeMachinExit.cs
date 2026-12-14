using UnityEngine;
using UnityEngine.UI;

public class CoffeeMachineExit : MonoBehaviour
{
    public GameObject coffeeMachineView;

    public void CloseMachine()
    {
        AudioManager.Play(SfxType.Click);
        Debug.Log("TOMBOL EXIT BERHASIL DIKLIK!");

        if (coffeeMachineView != null)
        {
            coffeeMachineView.SetActive(false);
        }
        else
        {
            Debug.LogError("CoffeeMachineView belum dihubungkan!");
        }
    }
}