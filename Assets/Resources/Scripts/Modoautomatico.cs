using UnityEngine;
using System.Collections;
public class Modoautomatico : MonoBehaviour
{
    public GameObject[]bloquesColores;
    public bool flag;
    private Coroutine Coroutine_Funcion1;

    private IEnumerator CorrutinaRotarAutomatico()
    {
            CambiarRojo();
            yield return new WaitForSeconds(2.5f);
            CambiarAmarillo();
            yield return new WaitForSeconds(2.5f);
            CambiarVerde();
            yield return new WaitForSeconds(2.5f);
            flag = false;
            RotarAutomatico();
    }
    //Funcion que llame a la corrutina
    public void RotarAutomatico()
    {
        if(flag == false)
        {
            flag = true;
            Debug.Log("pre_inicio corrutina");
           Coroutine_Funcion1 = StartCoroutine(CorrutinaRotarAutomatico());
        }
        

    }
    public void CambiarRojo()
    {
        //Enciende el indice 0 del array de bloque, que es el rojo
        bloquesColores[0].SetActive(true);
        //Apago los indices 1 y 2 del array de bloques, que son el amarillo y el verde
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);

    }
    public void CambiarAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);

    }

    public void CambiarVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);

    }
    public void DetenerAutomatico()
    {
        StopCoroutine(Coroutine_Funcion1);
        Coroutine_Funcion1 = null;
    }
}

