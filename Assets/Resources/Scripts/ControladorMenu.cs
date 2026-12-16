using UnityEngine;

public class ControladorMenu : MonoBehaviour
{
    //Bloque de variables
    public GameObject panel;
    public bool estaEncendido;
    
    //El bloque Start es como el Ready en Godot, es uno que se activa al iniciarse la escena solo una vez.
    void Start()
    {
        //Apagamos el panel
        panel.SetActive(false);
        //panel.active = false; (Asi lo haría yo)
    }
    
    //función para encender o apagar el panel alternamente
    public void ControlPanel()
    {
        //Condición, == es comparación
        if (estaEncendido == false) //Alternativamente puedes hacer if (!estaEncendido)
        {
            //Acción, = significa asignación
            estaEncendido = true;
            panel.SetActive(true);
            //Lanzo mensaje
            Debug.Log("He abierto el PINCHE panel");
        }
        else if (estaEncendido == true)
        {
            {
                //Acción, = significa asignación
                estaEncendido = false;
                panel.SetActive(false);
                //Lanzo mensaje
                Debug.Log("He cerrado el PINCHE panel");
            }
        }
    }
}
