using UnityEngine;
using UnityEditor;

public class InstalarAssets3 : EditorWindow
{
    [MenuItem("Newton/Instalar Assets 3ra Ley")]
    public static void Ejecutar()
    {
        // GLOBO - V1_HotAirBalloon_1
        string guidGlobo = "3e69eb46379c673428b72c2c490237a1";
        string pathGlobo = AssetDatabase.GUIDToAssetPath(guidGlobo);
        GameObject prefabGlobo = AssetDatabase.LoadAssetAtPath<GameObject>(pathGlobo);
        if (prefabGlobo != null)
        {
            GameObject globo = PrefabUtility.InstantiatePrefab(prefabGlobo) as GameObject;
            globo.name = "Globo";
            globo.transform.position = new Vector3(10, 0.5f, -8);
            globo.transform.rotation = Quaternion.identity;
            globo.transform.localScale = Vector3.one * 0.5f;
            Debug.Log("Globo instanciado: " + pathGlobo);
        }
        else Debug.LogError("No se encontro el globo. GUID: " + guidGlobo);

        // ASTRONAUTA A
        string guidAstro = "4be7a99d429a19840a38df28f88a8680";
        string pathAstro = AssetDatabase.GUIDToAssetPath(guidAstro);
        GameObject prefabAstro = AssetDatabase.LoadAssetAtPath<GameObject>(pathAstro);
        if (prefabAstro != null)
        {
            GameObject astroA = PrefabUtility.InstantiatePrefab(prefabAstro) as GameObject;
            astroA.name = "Astronauta_A";
            astroA.transform.position = new Vector3(-1, 0, -8);
            astroA.transform.rotation = Quaternion.Euler(0, 90, 0);
            astroA.transform.localScale = Vector3.one;

            GameObject astroB = PrefabUtility.InstantiatePrefab(prefabAstro) as GameObject;
            astroB.name = "Astronauta_B";
            astroB.transform.position = new Vector3(1, 0, -8);
            astroB.transform.rotation = Quaternion.Euler(0, -90, 0);
            astroB.transform.localScale = Vector3.one;
            Debug.Log("Astronautas instanciados: " + pathAstro);
        }
        else Debug.LogError("No se encontro el astronauta. GUID: " + guidAstro);

        // CARRO AZUL
        string guidCarro = "7ad45c544719e234b819ba76b8b00770";
        string pathCarro = AssetDatabase.GUIDToAssetPath(guidCarro);
        GameObject prefabCarro = AssetDatabase.LoadAssetAtPath<GameObject>(pathCarro);
        if (prefabCarro != null)
        {
            GameObject carroA = PrefabUtility.InstantiatePrefab(prefabCarro) as GameObject;
            carroA.name = "Carrito_Azul";
            carroA.transform.position = new Vector3(-10, 0, -8);
            carroA.transform.rotation = Quaternion.Euler(0, 90, 0);
            carroA.transform.localScale = Vector3.one * 0.4f;

            GameObject carroB = PrefabUtility.InstantiatePrefab(prefabCarro) as GameObject;
            carroB.name = "Carrito_Rojo";
            carroB.transform.position = new Vector3(-8, 0, -8);
            carroB.transform.rotation = Quaternion.Euler(0, -90, 0);
            carroB.transform.localScale = Vector3.one * 0.4f;
            Debug.Log("Carros instanciados: " + pathCarro);
        }
        else Debug.LogError("No se encontro el carro. GUID: " + guidCarro);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("InstalarAssets3: Listo.");
    }
}
