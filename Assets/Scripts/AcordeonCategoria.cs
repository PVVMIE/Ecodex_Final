using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AcordeonCategoria : MonoBehaviour
{
    public GameObject contenidoExpandible;
    public RectTransform flecha;
    public Button botonEncabezado;
    public AudioClip clipAudio;
    public TextMeshProUGUI textoDescripcion; // Arrastra aqui el Texto_Vidrio

    private bool expandido = false;

    private void Start()
    {
        if (contenidoExpandible != null) contenidoExpandible.SetActive(false);
        if (botonEncabezado != null) botonEncabezado.onClick.AddListener(Toggle);
    }

    public void Toggle()
    {
        expandido = !expandido;
        if (contenidoExpandible != null) contenidoExpandible.SetActive(expandido);
        if (flecha != null) flecha.localRotation = Quaternion.Euler(0, 0, expandido ? 180f : 0f);

        if (AudioManager.Instance != null)
        {
            if (expandido && clipAudio != null) AudioManager.Instance.PlayNarracion(clipAudio);
            else AudioManager.Instance.DetenerNarracion();
        }

        if (expandido && textoDescripcion != null && contenidoExpandible != null)
        {
            // Forzamos que TMP calcule cuanto espacio necesita el texto
            textoDescripcion.ForceMeshUpdate();
            float alturaTexto = textoDescripcion.preferredHeight;

            RectTransform rectContenido = contenidoExpandible.GetComponent<RectTransform>();
            if (rectContenido != null)
            {
                rectContenido.sizeDelta = new Vector2(rectContenido.sizeDelta.x, alturaTexto + 20f); // +20 de padding
            }
        }

        // Reconstruye todo el arbol de layouts de arriba hacia abajo
        Canvas.ForceUpdateCanvases();
        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());

        Transform padre = transform.parent;
        if (padre != null)
        {
            RectTransform rectPadre = padre.GetComponent<RectTransform>();
            if (rectPadre != null)
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectPadre);
        }
    }
}