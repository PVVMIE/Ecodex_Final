using UnityEngine;
using UnityEngine.SceneManagement; // ¡Esta línea es obligatoria para cargar escenas!

public class ManejadorDeEscenas : MonoBehaviour
{
    // Esta es la función que llamarán tus botones
    public void CambiarEscena(string nombreDeLaEscena)
    {
        SceneManager.LoadScene(nombreDeLaEscena);
    }
}
