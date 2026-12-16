using UnityEngine;
using UnityEngine.SceneManagement;
public class Menu : MonoBehaviour
{
   public void regresar_menu()
    {
        SceneManager.LoadScene("Menu");

        Debug.Log("Cambio de escena realizado");

        Debug.LogWarning("Cambio de escena realizado");
    }
}
