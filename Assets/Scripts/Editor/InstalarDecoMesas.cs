using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class InstalarDecoMesas : EditorWindow
{
    [MenuItem("Newton/Instalar Deco Mesas")]
    public static void Ejecutar()
    {
        // Limpiar deco anterior
        string[] eliminar = {
            "D1_Beaker1","D1_BeakerW","D1_Tube1","D1_Tube2","D1_TubeRack","D1_Flask",
            "D2_Cylinder","D2_FlorFlask","D2_Stand","D2_Funnel","D2_Beaker2","D2_BeakerW2",
            "D3_Tube1","D3_TubeRack","D3_Beaker","D3_Cylinder","D3_FlorFlask","D3_Flask",
            // Esquinas mesas experimento
            "E1_Tube1","E1_Beaker","E1_Flask",
            "E2_Tube1","E2_Cylinder","E2_Flask",
            "E3_Tube1","E3_Beaker","E3_Funnel"
        };
        foreach (var n in eliminar)
        { var g = GameObject.Find(n); if (g != null) Undo.DestroyObjectImmediate(g); }

        float y = 0.85f;

        // MESA DECORATIVA 1 - izquierda (Z=-3)
        Poner("1836ec5a4a9706d42b8941d84940196f", "D1_Beaker1",  new Vector3(-12f, y, -3f));
        Poner("24c728c68968f6447b856666f27564a5", "D1_BeakerW",  new Vector3(-11f, y, -3f));
        Poner("35a0ff405c028a84ea19cdd98c893fd9", "D1_Tube1",    new Vector3(-10f, y, -3f));
        Poner("35a0ff405c028a84ea19cdd98c893fd9", "D1_Tube2",    new Vector3(-9.5f,y, -3f));
        Poner("6a6487b4b31c5b44db6e658d47143b49", "D1_TubeRack", new Vector3(-9f,  y, -3f));
        Poner("e833bb11c8758f44a98ec0e99fba76d9", "D1_Flask",    new Vector3(-8f,  y, -3f));

        // MESA DECORATIVA 2 - centro (Z=-3)
        Poner("820eb138b931c5e428d3fba6a0c81a0c", "D2_Cylinder",  new Vector3(-1.5f,y, -3f));
        Poner("5946c1452d879cf4bb19e57f7179e519", "D2_FlorFlask", new Vector3(-0.5f,y, -3f));
        Poner("5a995f9fd8fafcf479304ec16ce9c299", "D2_Stand",     new Vector3(0.5f, y, -3f));
        Poner("98b82dfb9bbe8a04ca7f7f1980e08f8c", "D2_Funnel",    new Vector3(1.5f, y, -3f));
        Poner("44fed6aff454809469effaac1a0b86ed", "D2_Beaker2",   new Vector3(-2f,  y, -3f));
        Poner("24c728c68968f6447b856666f27564a5", "D2_BeakerW2",  new Vector3(2f,   y, -3f));

        // MESA DECORATIVA 3 - derecha (Z=-3)
        Poner("35a0ff405c028a84ea19cdd98c893fd9", "D3_Tube1",     new Vector3(8f,   y, -3f));
        Poner("6a6487b4b31c5b44db6e658d47143b49", "D3_TubeRack",  new Vector3(9f,   y, -3f));
        Poner("1836ec5a4a9706d42b8941d84940196f", "D3_Beaker",    new Vector3(10f,  y, -3f));
        Poner("820eb138b931c5e428d3fba6a0c81a0c", "D3_Cylinder",  new Vector3(11f,  y, -3f));
        Poner("5946c1452d879cf4bb19e57f7179e519", "D3_FlorFlask", new Vector3(12f,  y, -3f));
        Poner("e833bb11c8758f44a98ec0e99fba76d9", "D3_Flask",     new Vector3(12.5f,y, -3f));

        // ESQUINAS MESA CARRITOS (X=-10, Z=-10)
        // Esquina izquierda lejana - fuera del rango de movimiento
        Poner("35a0ff405c028a84ea19cdd98c893fd9", "E1_Tube1",   new Vector3(-12.4f, y, -11.4f));
        Poner("1836ec5a4a9706d42b8941d84940196f", "E1_Beaker",  new Vector3(-12.4f, y, -10.8f));
        // Esquina derecha lejana
        Poner("e833bb11c8758f44a98ec0e99fba76d9", "E1_Flask",   new Vector3(-7.6f, y, -11.4f));

        // ESQUINAS MESA ASTRONAUTAS (X=0, Z=-10)
        // Esquina izquierda
        Poner("35a0ff405c028a84ea19cdd98c893fd9", "E2_Tube1",    new Vector3(-2.4f, y, -11.4f));
        Poner("820eb138b931c5e428d3fba6a0c81a0c", "E2_Cylinder", new Vector3(-2.4f, y, -10.8f));
        // Esquina derecha
        Poner("98b82dfb9bbe8a04ca7f7f1980e08f8c", "E2_Flask",    new Vector3(2.4f, y, -11.4f));

        // ESQUINAS MESA GLOBO (X=10, Z=-10)
        // Esquina izquierda
        Poner("35a0ff405c028a84ea19cdd98c893fd9", "E3_Tube1",   new Vector3(7.6f, y, -11.4f));
        Poner("1836ec5a4a9706d42b8941d84940196f", "E3_Beaker",  new Vector3(7.6f, y, -10.8f));
        // Esquina derecha
        Poner("98b82dfb9bbe8a04ca7f7f1980e08f8c", "E3_Funnel",  new Vector3(12.4f, y, -11.4f));

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Deco Mesas OK");
    }

    static void Poner(string guid, string nom, Vector3 pos)
    {
        string path = AssetDatabase.GUIDToAssetPath(guid);
        if (string.IsNullOrEmpty(path)) { Debug.LogWarning("GUID no encontrado: " + guid); return; }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) { Debug.LogWarning("Prefab null: " + path); return; }
        var go = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        go.name = nom;
        go.transform.position = pos;
        go.transform.rotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
    }
}
