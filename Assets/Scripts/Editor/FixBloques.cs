using UnityEngine;
using UnityEditor;

public class FixBloques : EditorWindow
{
    [MenuItem("Newton/Fix Bloques")]
    public static void Ejecutar()
    {
        FixBloque("Bloque_1kg", 1f);
        FixBloque("Bloque_3kg", 3f);
        FixBloque("Bloque_5kg", 5f);
        Debug.Log("Newton/Fix Bloques: OK");
        EditorUtility.SetDirty(UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects()[0]);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
    }

    static void FixBloque(string nombre, float masa)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) { Debug.LogWarning("No encontrado: " + nombre); return; }

        var bc = go.GetComponent<BloqueController>();
        if (bc != null)
        {
            bc.masa = masa;
            EditorUtility.SetDirty(bc);
        }

        var rb = go.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.mass = masa;
            // FreezeX=2, FreezeY=4, FreezeRotX=8, FreezeRotY=16, FreezeRotZ=32 = 62
            // Z queda libre para moverse
            rb.constraints = (RigidbodyConstraints)62;
            EditorUtility.SetDirty(rb);
        }

        var col = go.GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = false;
            EditorUtility.SetDirty(col);
        }

        Debug.Log($"{nombre}: masa={masa}, constraints=62, isTrigger=false");
    }
}
