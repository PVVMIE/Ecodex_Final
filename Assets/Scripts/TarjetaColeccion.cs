using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TarjetaColeccion : MonoBehaviour
{
    public string idObjeto;
    public GameObject overlayBloqueado;
    public Image icono;
    public Sprite iconoDesbloqueado;
    public TextMeshProUGUI textoNombre;
    public string nombreObjeto;
    public TextMeshProUGUI textoConteo;

    private void Start()
    {
        ActualizarTarjeta();
    }

    public void ActualizarTarjeta()
    {
        // Llamamos al ProgresoManager para saber cuántas veces se escaneó
        int conteo = ProgresoManager.ObtenerConteo(idObjeto);

        // Siempre mostramos el nombre del objeto (Ej: "Botella de Plástico")
        if (textoNombre != null)
        {
            textoNombre.text = nombreObjeto;
        }

        if (conteo > 0)
        {
            // DESBLOQUEADO
            if (overlayBloqueado != null) overlayBloqueado.SetActive(false);

            if (textoConteo != null)
            {
                textoConteo.text = "Escaneado: " + conteo + (conteo == 1 ? " vez" : " veces");
            }

            if (iconoDesbloqueado != null && icono != null)
            {
                icono.sprite = iconoDesbloqueado;
            }
        }
        else
        {
            // BLOQUEADO (conteo es 0)
            if (overlayBloqueado != null) overlayBloqueado.SetActive(true);

            // ESTA ES LA MAGIA: Forzamos a que el texto se borre para que no diga "New Text"
            if (textoConteo != null)
            {
                textoConteo.text = "";
            }
        }
    }
}