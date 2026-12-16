using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    public void IrGameplay()
    {
        SceneManager.LoadScene("Gameplay");
        Debug.Log("He cambiado de escena");

    }
}
