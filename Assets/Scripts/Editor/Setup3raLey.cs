using UnityEngine;
using UnityEditor;

public class Setup3raLey : EditorWindow
{
    [MenuItem("Newton/Setup 3ra Ley")]
    public static void Ejecutar()
    {
        // Adjuntar camara
        if (Camera.main != null)
        {
            if (Camera.main.GetComponent<Camara3Lab>() == null)
            {
                Camera.main.gameObject.AddComponent<Camara3Lab>();
                Debug.Log("Camara3Lab adjuntada.");
            }
            else Debug.Log("Camara3Lab ya existe.");
        }

        // Convertir materiales magenta a URP
        // Astronautas
        FixMaterials("Astronauta_A");
        FixMaterials("Astronauta_B");
        FixMaterials("Carrito_Azul");
        FixMaterials("Carrito_Rojo");

        EditorUtility.SetDirty(Camera.main);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("Setup 3ra Ley: OK");
    }

    static void FixMaterials(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) { Debug.LogWarning("No encontrado: " + nombre); return; }

        // URP Lit shader
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) { Debug.LogWarning("Shader URP/Lit no encontrado"); return; }

        Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
        foreach (var r in renderers)
        {
            foreach (var mat in r.sharedMaterials)
            {
                if (mat != null && mat.shader != null && mat.shader.name != "Universal Render Pipeline/Lit")
                {
                    mat.shader = urpLit;
                    EditorUtility.SetDirty(mat);
                }
            }
        }
        Debug.Log("Materiales corregidos en: " + nombre + " (" + renderers.Length + " renderers)");
    }
}
