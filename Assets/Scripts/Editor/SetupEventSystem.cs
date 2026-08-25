using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEditor;

public class SetupEventSystem : EditorWindow
{
    [MenuItem("Newton/Setup EventSystem")]
    public static void Ejecutar()
    {
        // Verificar si ya existe
        EventSystem existing = FindFirstObjectByType<EventSystem>();
        if (existing != null)
        {
            Debug.Log("EventSystem ya existe en la escena.");
            return;
        }

        GameObject go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();

        // Usar InputSystemUIInputModule si el New Input System esta activo
        var inputModule = go.AddComponent<InputSystemUIInputModule>();
        if (inputModule == null)
            go.AddComponent<StandaloneInputModule>();

        Debug.Log("EventSystem creado correctamente con InputSystemUIInputModule.");
    }
}
