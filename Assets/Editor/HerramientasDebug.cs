#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

public class HerramientasDebug
{
    [MenuItem("Ecodex/Borrar Progreso Guardado")]
    static void BorrarProgreso()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Progreso borrado. Vuelve a probar desde cero.");
    }
}
#endif
