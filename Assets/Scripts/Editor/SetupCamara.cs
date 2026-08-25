using UnityEngine;
using UnityEditor;

public class SetupCamara : EditorWindow
{
    [MenuItem("Newton/Setup Camara")]
    public static void Ejecutar()
    {
        GameObject cam = GameObject.Find("Main Camera");
        if (cam == null) { Debug.LogError("No se encontro Main Camera"); return; }

        CamaraLaboratorio comp = cam.GetComponent<CamaraLaboratorio>();
        if (comp == null)
        {
            comp = cam.AddComponent<CamaraLaboratorio>();
            Debug.Log("CamaraLaboratorio agregada a Main Camera.");
        }
        else
        {
            Debug.Log("CamaraLaboratorio ya estaba en Main Camera.");
        }
    }
}
