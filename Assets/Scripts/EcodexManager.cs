using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EcodexManager : MonoBehaviour
{
    [Header("Configuracion de Pantallas")]
    public GameObject canvasMenu;
    public GameObject targetLata;
    public GameObject canvasInterfazFinal;

    [Header("Configuracion de Sonido (click UI)")]
    public AudioSource audioSource;
    public AudioClip clickSound;

    [Header("Paneles (Panel Buscando = Panel_Instruccion)")]
    public GameObject panelPokedex;
    public GameObject panelBuscando;

    [Header("Panel Pokedex - Contenido")]
    public TextMeshProUGUI textoTitulo;
    public TextMeshProUGUI textoXP;

    [Header("Panel Pokedex - Filas de Recomendacion")]
    public GameObject fila1;
    public TextMeshProUGUI textoItem1;
    public GameObject fila2;
    public TextMeshProUGUI textoItem2;
    public GameObject fila3;
    public TextMeshProUGUI textoItem3;

    [Header("Panel Pokedex - Chips de Materiales")]
    public GameObject chip1;
    public Image fondoChip1;
    public Image puntoColor1;
    public TextMeshProUGUI textoChip1;
    public GameObject chip2;
    public Image fondoChip2;
    public Image puntoColor2;
    public TextMeshProUGUI textoChip2;
    public GameObject chip3;
    public Image fondoChip3;
    public Image puntoColor3;
    public TextMeshProUGUI textoChip3;

    [Header("Base de Datos de Objetos")]
    public ObjetoReciclable[] objetosReciclables;

    private void Awake()
    {
        if (canvasMenu == null || canvasInterfazFinal == null || targetLata == null)
        {
            // Esta instancia no tiene las referencias del escaner (probablemente es una copia
            // duplicada en otra escena). No hacemos nada para evitar errores.
            return;
        }

        canvasMenu.SetActive(true);
        canvasInterfazFinal.SetActive(false);
        targetLata.SetActive(false);
        panelPokedex.SetActive(false);
        panelBuscando.SetActive(true);
    }

    public void AbrirEscaner()
    {
        ReproducirSonido();
        canvasMenu.SetActive(false);
        targetLata.SetActive(true);
        canvasInterfazFinal.SetActive(true);
        panelPokedex.SetActive(false);
        panelBuscando.SetActive(true);
    }

    public void VolverAlMenu()
    {
        ReproducirSonido();
        if (AudioManager.Instance != null)
            AudioManager.Instance.DetenerNarracion();

        canvasMenu.SetActive(true);
        targetLata.SetActive(false);
        canvasInterfazFinal.SetActive(false);
        panelPokedex.SetActive(false);
        panelBuscando.SetActive(false);
    }

    public void MostrarResultado(string idObjeto)
    {
        ObjetoReciclable data = System.Array.Find(objetosReciclables, o => o.id == idObjeto);
        if (data == null)
        {
            Debug.LogWarning("No se encontro data para: " + idObjeto);
            return;
        }

        int xpGanado = ProgresoManager.RegistrarEscaneo(idObjeto, out bool esPrimeraVez);

        textoTitulo.text = data.nombreObjeto;
        textoXP.text = esPrimeraVez
            ? "¡Primera vez! +" + xpGanado + " XP"
            : "+" + xpGanado + " XP";

        ConfigurarFila(fila1, textoItem1, data.recomendacion1);
        ConfigurarFila(fila2, textoItem2, data.recomendacion2);
        ConfigurarFila(fila3, textoItem3, data.recomendacion3);

        ConfigurarChip(chip1, fondoChip1, puntoColor1, textoChip1, data.partes, 0);
        ConfigurarChip(chip2, fondoChip2, puntoColor2, textoChip2, data.partes, 1);
        ConfigurarChip(chip3, fondoChip3, puntoColor3, textoChip3, data.partes, 2);

        if (AudioManager.Instance != null && data.audioNarracion != null)
            AudioManager.Instance.PlayNarracion(data.audioNarracion);

        panelBuscando.SetActive(false);
        panelPokedex.SetActive(true);
    }

    private void ConfigurarFila(GameObject fila, TextMeshProUGUI texto, string contenido)
    {
        bool tieneContenido = !string.IsNullOrEmpty(contenido);
        fila.SetActive(tieneContenido);
        if (tieneContenido) texto.text = contenido;
    }

    private void ConfigurarChip(GameObject chip, Image fondo, Image punto, TextMeshProUGUI texto, ParteMaterial[] partes, int indice)
    {
        bool tieneParte = partes != null && indice < partes.Length && partes[indice] != null;
        chip.SetActive(tieneParte);
        if (!tieneParte) return;
        ParteMaterial p = partes[indice];
        texto.text = p.nombreParte + " <size=70%>(" + p.tachoNombre + ")</size>";
        if (ColorUtility.TryParseHtmlString(p.colorHex, out Color c))
        {
            punto.color = c;
            fondo.color = new Color(c.r, c.g, c.b, 0.22f);
            texto.color = new Color(c.r * 0.35f, c.g * 0.35f, c.b * 0.35f);
        }
    }

    public void MostrarResultado_Metal() => MostrarResultado("categoria_metal");
    public void MostrarResultado_Plastico() => MostrarResultado("categoria_plastico");
    public void MostrarResultado_Vidrio() => MostrarResultado("categoria_vidrio");
    public void MostrarResultado_Carton() => MostrarResultado("categoria_carton");
    public void MostrarResultado_Tetrapak() => MostrarResultado("categoria_tetrapak");
    public void MostrarResultado_Papel() => MostrarResultado("categoria_papel");

    public void EscanearOtro()
    {
        ReproducirSonido();
        if (AudioManager.Instance != null)
            AudioManager.Instance.DetenerNarracion();

        panelPokedex.SetActive(false);
        panelBuscando.SetActive(true);
    }

    public void MostrarBuscando()
    {
        panelPokedex.SetActive(false);
        panelBuscando.SetActive(true);
    }

    private void ReproducirSonido()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }
}