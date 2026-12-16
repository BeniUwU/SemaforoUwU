using UnityEngine;
using System.Collections;

public class ModoAutomatico : MonoBehaviour
{
    //Añadimos bloquesColores como array de GameObjects
    public GameObject[] bloquesColores;
    public bool flag;
    private Coroutine miCorrutina;

    //Corrutina, normalmente private 
    private IEnumerator CorrutinaRotarAutomatico()
    {
        if (flag == false)
        CambiarRojo();
        yield return new WaitForSeconds(0.5f);
        CambiarAmarillo();
        yield return new WaitForSeconds(0.5f);
        CambiarVerde();
        yield return new WaitForSeconds(0.5f);
        flag = false;
        RotarAutomatico();
    }

    public void RotarAutomatico()
    {
        if (flag == false) 
        {
            miCorrutina = StartCoroutine(CorrutinaRotarAutomatico());
        }
        flag = true;
    }

    public void DetenerCorrutinas()
    {
        //Detiene todas las corrutinas que estén activas en la escena
        StopAllCoroutines();
    }

    public void DetenerUnaCorrutina()
    {
        //Detiene la corrutina que le he especificado, en este caso miCorrutina
        StopCoroutine(miCorrutina);
        //Buena practica
        miCorrutina = null;
    }

    public void CambiarRojo()
    {
        //Enciendo el indice 0 del array de bloques, que es el rojo
        bloquesColores[0].SetActive(true);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarAmarillo()
    {
        //Enciendo el indice 1 del array de bloques, que es el amarillo
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(true);
        bloquesColores[2].SetActive(false);
    }

    public void CambiarVerde()
    {
        //Enciendo el indice 2 del array de bloques, que es el verde
        bloquesColores[0].SetActive(false);
        bloquesColores[1].SetActive(false);
        bloquesColores[2].SetActive(true);
    }

}
