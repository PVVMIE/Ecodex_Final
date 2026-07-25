using UnityEngine;

public class BotonVolverGuia : MonoBehaviour
{
    public void Volver()
    {
        ManejadorDeEscenas manejador = FindObjectOfType<ManejadorDeEscenas>();
        if (manejador != null)
        {
            manejador.CambiarEscena("SampleScene");
        }
        else
        {
            Debug.LogError("No se encontró ManejadorDeEscenas. Asegúrate de iniciar el juego desde SampleScene.");
        }
    }
}
