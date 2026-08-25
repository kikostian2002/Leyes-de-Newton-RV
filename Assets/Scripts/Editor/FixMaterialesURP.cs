using UnityEngine;
using UnityEditor;

public class FixMaterialesURP : EditorWindow
{
    [MenuItem("Newton/Fix Materiales URP")]
    public static void Ejecutar()
    {
        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null) { Debug.LogError("Shader URP/Lit no encontrado"); return; }

        // Crear materiales solidos nuevos para carros y astronautas
        CrearYAsignar("Carrito_Azul",  urpLit, new Color(0.1f,0.3f,0.9f),  "Mat_CarroAzul");
        CrearYAsignar("Carrito_Rojo",  urpLit, new Color(0.8f,0.15f,0.1f), "Mat_CarroRojo");
        CrearYAsignar("Astronauta_A",  urpLit, new Color(0.85f,0.55f,0.1f),"Mat_AstroA");
        CrearYAsignar("Astronauta_B",  urpLit, new Color(0.85f,0.85f,0.85f),"Mat_AstroB");

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("Fix Materiales: Completado.");
    }

    static void CrearYAsignar(string goNombre, Shader shader, Color color, string matNombre)
    {
        GameObject go = GameObject.Find(goNombre);
        if (go == null) { Debug.LogWarning("No encontrado: " + goNombre); return; }

        // Crear material opaco nuevo
        Material mat = new Material(shader);
        mat.name = matNombre;
        mat.color = color;
        mat.SetFloat("_Surface", 0f);      // Opaque
        mat.SetFloat("_AlphaClip", 0f);
        mat.EnableKeyword("_NORMALMAP");
        mat.renderQueue = 2000;

        string path = "Assets/Materials/" + matNombre + ".mat";
        // Si ya existe lo elimina primero
        AssetDatabase.DeleteAsset(path);
        AssetDatabase.CreateAsset(mat, path);

        // Asignar a todos los renderers del objeto y sus hijos
        Renderer[] rends = go.GetComponentsInChildren<Renderer>(true);
        foreach (var r in rends)
        {
            int count = r.sharedMaterials.Length;
            Material[] newMats = new Material[count];
            for (int i = 0; i < count; i++) newMats[i] = mat;
            r.sharedMaterials = newMats;
            EditorUtility.SetDirty(r);
        }
        Debug.Log(goNombre + ": " + rends.Length + " renderers -> " + matNombre);
    }
}
