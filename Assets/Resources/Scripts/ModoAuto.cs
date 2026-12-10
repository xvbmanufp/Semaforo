
using UnityEngine;
using System.Collections;

public class ModoAuto : MonoBehaviour
{
    //Bloque de variables
    public GameObject[] bloquesColores;
    private Coroutine miCorrutina;


    //Corrutina
    private IEnumerator CorrutinaRotarAutomatico()
    {
        while (true)
        {
            CambiarARojo();
            yield return new WaitForSeconds(2.5f);

            CambiarAAmarillo();
            yield return new WaitForSeconds(2.5f);

            CambiarAVerde();
            yield return new WaitForSeconds(2.5f);
        }
    }

    //Función que llama a la corrutina
    public void RotarAutomatico()
    {
        if (miCorrutina == null)
        {
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
    }

    //Función para detener la corrutina
    public void DetenerUnaCorrutina()
    {
        if (miCorrutina != null)
        {
            StopCoroutine(miCorrutina);
            miCorrutina = null;
        }
    }


    public void CambiarARojo()
    {
        bloquesColores[0].SetActive(true);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarAAmarillo()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarAVerde()
    {
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }
}
