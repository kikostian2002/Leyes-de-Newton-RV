using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class InstalarSillasDeco : EditorWindow
{
    [MenuItem("Newton/Instalar Sillas Deco")]
    public static void Ejecutar()
    {
        // 2 sillas por cada mesa decorativa delantera
        // Mesa Deco 1 - izquierda (X=-10, Z=-3)
        Poner("00f2ce65178270a459700e0c08c55a4f", "SillaD1_A", new Vector3(-11.5f, 0, -1f), new Vector3(0, 180, 0));
        Poner("00f2ce65178270a459700e0c08c55a4f", "SillaD1_B", new Vector3(-8.5f,  0, -1f), new Vector3(0, 180, 0));

        // Mesa Deco 2 - centro (X=0, Z=-3)
        Poner("00f2ce65178270a459700e0c08c55a4f", "SillaD2_A", new Vector3(-1.5f, 0, -1f), new Vector3(0, 180, 0));
        Poner("00f2ce65178270a459700e0c08c55a4f", "SillaD2_B", new Vector3(1.5f,  0, -1f), new Vector3(0, 180, 0));

        // Mesa Deco 3 - derecha (X=10, Z=-3)
        Poner("00f2ce65178270a459700e0c08c55a4f", "SillaD3_A", new Vector3(8.5f,  0, -1f), new Vector3(0, 180, 0));
        Poner("00f2ce65178270a459700e0c08c55a4f", "SillaD3_B", new Vector3(11.5f, 0, -1f), new Vector3(0, 180, 0));

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Sillas deco instaladas OK");
    }

    static void Poner(string guid, string nom, Vector3 pos, Vector3 rotE)
    {
        string path = AssetDatabase.GUIDToAssetPath(guid);
        if (string.IsNullOrEmpty(path)) { Debug.LogWarning("GUID no encontrado: " + guid); return; }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) { Debug.LogWarning("Prefab null: " + path); return; }
        var go = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        go.name = nom;
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(rotE));
        go.transform.localScale = Vector3.one;
    }
}
