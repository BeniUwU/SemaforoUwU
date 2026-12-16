using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
    //Función para ir a la escena de gameplay
    public void IrGameplay() 
    {
        //Llamada para cambiar de escena a "Gameplay"
        SceneManager.LoadScene("Gameplay");
        //Mensaje de confirmación por consola
        Debug.Log("Escena cambiada UwU");
        Debug.LogWarning("Cuidado, hay una bruja cerca");
        Debug.LogError("Te ha salido un error, pinche furro");
    }

    public void IrMenu()
    {
        SceneManager.LoadScene("Menu");
    }

}
