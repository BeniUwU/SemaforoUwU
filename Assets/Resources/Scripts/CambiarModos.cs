using UnityEngine;
using System.Collections;

public class CambiarModos : MonoBehaviour
{
    //Añadimos bloquesColores como array de GameObjects
    //Accedemos a ModoAutomatico.cs
    public ModoAutomatico SModoAuto;
    public bool flag2;
    //Seteando botones de verdad
    public GameObject botonAuto;
    public GameObject botonManual;
    public GameObject botonRojo;
    public GameObject botonAmarillo;
    public GameObject botonVerde;


    public void CambiarManual()
    {
        Debug.Log("Ay dios mio");
        //Usamos el CambiarRojo de ModoAutomatico para reiniciar el semaforo
        SModoAuto.CambiarRojo();
        Debug.Log("Ay dios mio cambia a rooj");
        //Aparece el boton Manual y desaparece el auto
        botonManual.SetActive(false);
        botonAmarillo.SetActive(true);
        botonAuto.SetActive(false);
        SModoAuto.DetenerCorrutinas();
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
            botonManual.SetActive(false);
            botonAuto.SetActive(true);
            botonRojo.SetActive(false);
            botonAmarillo.SetActive(false);
            botonVerde.SetActive(false);
            flag2 = true;
        }
    }

}
