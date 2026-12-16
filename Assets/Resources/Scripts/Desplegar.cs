using UnityEngine;

public class Desplegar : MonoBehaviour
{
    public GameObject Panel;
    public bool On;

    void start()
    {
        Panel.SetActive(false);

    }

    public void Control_Panel()
    {
        if(On == false)
        {
            On = true;
            Panel.SetActive(true);
            Debug.Log("Panel Abierto");
        }
        else
        {
            On = false;
            Panel.SetActive(false);
            Debug.Log("Panel Cerrado");
        }
    }
}
