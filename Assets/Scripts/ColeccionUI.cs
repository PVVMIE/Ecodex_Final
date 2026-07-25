using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class ColeccionUI : MonoBehaviour
{
    public Slider barraProgreso;
    public TextMeshProUGUI textoXP;
    public TextMeshProUGUI textoNivel;

    void Start()
    {
        int nivel = ProgresoManager.ObtenerNivel();
        int xpEnNivel = ProgresoManager.ObtenerXPEnNivelActual();

        barraProgreso.value = (float)xpEnNivel / ProgresoManager.XPPorNivel;
        textoXP.text = xpEnNivel + "/" + ProgresoManager.XPPorNivel + " XP";
        textoNivel.text = "Nivel " + nivel;
    }
}