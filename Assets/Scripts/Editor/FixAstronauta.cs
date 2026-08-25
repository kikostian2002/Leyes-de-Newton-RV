using UnityEngine;
using UnityEditor;

public class FixAstronauta : EditorWindow
{
    [MenuItem("Newton/Fix Astronauta Input")]
    public static void Ejecutar()
    {
        // Deshabilitar AstronautPlayer en ambos astronautas
        FixGO("Astronauta_A");
        FixGO("Astronauta_B");
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("Fix Astronauta: OK");
    }

    static void FixGO(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) { Debug.LogWarning("No encontrado: " + nombre); return; }

        // Buscar y deshabilitar todos los MonoBehaviour del asset del astronauta
        var scripts = go.GetComponentsInChildren<MonoBehaviour>(true);
        foreach (var s in scripts)
        {
            string typeName = s.GetType().Name;
            if (typeName == "AstronautPlayer" || typeName == "AstronautThirdPersonCamera")
            {
                s.enabled = false;
                EditorUtility.SetDirty(s);
                Debug.Log("Deshabilitado: " + typeName + " en " + nombre);
            }
        }

        // Tambien deshabilitar cualquier Animator que pueda interferir
        var animators = go.GetComponentsInChildren<Animator>(true);
        foreach (var a in animators)
        {
            a.enabled = false;
            EditorUtility.SetDirty(a);
        }
    }
}
