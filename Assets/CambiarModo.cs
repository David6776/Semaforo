using UnityEngine;
using System.Collections;
public class CambiarModo : MonoBehaviour
{

    //Añadimos bloquesColores como array de GameObjects
    //Accedemos a ModoAutomatico.cs
    public Modoautomatico SModoAuto;
    public bool flag2;
    //Seteando botones de verdad
    public GameObject BotonAutodefinitivo;
    public GameObject BotonManual;
    public GameObject Button_Rojo;
    public GameObject Button_Amarillo;
    public GameObject Button_Verde;


    public void CambiarManual()
    {
        Debug.Log("Ay dios mío");
        //Usamos el CambiarRojo de ModoAutomatico para reiniciar el semaforo
        SModoAuto.CambiarRojo();
        Debug.Log("Ay dios mio cambia a rooj");
        //Aparece el boton Manual y desaparece el auto
        BotonManual.SetActive(false);
        Button_Amarillo.SetActive(true);
        BotonAutodefinitivo.SetActive(false);
        SModoAuto.DetenerAutomatico();
        flag2 = false;
    }

    public void CambiarAuto()
    {
        if (flag2 == false)
        {
            //Usamos el CambiarRojo de ModoAutomatico para reiniciar el semaforo
            SModoAuto.CambiarRojo();
            //Aparece el boton auto y desaparece el manual
            SModoAuto.flag = false;
            BotonManual.SetActive(false);
            BotonAutodefinitivo.SetActive(true);
            Button_Rojo.SetActive(false);
            Button_Amarillo.SetActive(false);
            Button_Verde.SetActive(false);
            flag2 = true;
        }
    }

}
