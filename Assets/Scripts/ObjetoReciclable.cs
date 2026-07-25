using UnityEngine;

[System.Serializable]
public class ParteMaterial
{
    public string nombreParte;   // ej: "Cuerpo", "Etiqueta"
    public string tachoNombre;   // ej: "amarillo", "azul"
    public string colorHex;      // ej: "#BA7517"
}

[System.Serializable]
public class ObjetoReciclable
{
    [Header("Identificacion")]
    public string id;
    public string nombreObjeto;

    [Header("Audio")]
    public AudioClip audioNarracion;

    [Header("Recomendaciones (hasta 3, deja vacio si no aplica)")]
    public string recomendacion1;
    public string recomendacion2;
    public string recomendacion3;

    [Header("Materiales/Partes (hasta 3, deja vacio si no aplica)")]
    public ParteMaterial[] partes;
}