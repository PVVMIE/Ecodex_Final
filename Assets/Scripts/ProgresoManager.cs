using UnityEngine;

public class ProgresoManager : MonoBehaviour
{
    [Header("Objetos reciclables (IDs)")]
    public string[] idsObjetos = {
        "categoria_metal",
        "categoria_plastico",
        "categoria_vidrio",
        "categoria_carton",
        "categoria_tetrapak",
        "categoria_papel"
    };

    public const int XPPrimeraVez = 15;
    public const int XPRepetido = 10;
    public const int XPPorNivel = 100;

    public static bool YaFueReciclado(string id)
    {
        return PlayerPrefs.HasKey("reciclado_" + id);
    }

    public static int RegistrarEscaneo(string id, out bool esPrimeraVez)
    {
        esPrimeraVez = !YaFueReciclado(id);
        int xpGanado = esPrimeraVez ? XPPrimeraVez : XPRepetido;

        if (esPrimeraVez)
            PlayerPrefs.SetInt("reciclado_" + id, 1);

        int xpTotal = PlayerPrefs.GetInt("xpTotal", 0) + xpGanado;
        PlayerPrefs.SetInt("xpTotal", xpTotal);
        int conteo = PlayerPrefs.GetInt("conteo_" + id, 0) + 1;
        PlayerPrefs.SetInt("conteo_" + id, conteo);
        PlayerPrefs.Save();

        return xpGanado;
    }

    public static int ObtenerXPTotal() => PlayerPrefs.GetInt("xpTotal", 0);
    public static int ObtenerNivel() => (ObtenerXPTotal() / XPPorNivel) + 1;
    public static int ObtenerXPEnNivelActual() => ObtenerXPTotal() % XPPorNivel;

    public int ContarReciclados()
    {
        int contador = 0;
        foreach (string id in idsObjetos)
            if (YaFueReciclado(id)) contador++;
        return contador;
    }

    public static int ObtenerConteo(string id)
    {
        return PlayerPrefs.GetInt("conteo_" + id, 0);
    }
}