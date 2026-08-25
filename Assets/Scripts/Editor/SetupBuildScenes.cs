using UnityEditor;
using UnityEngine;

public class SetupBuildScenes : EditorWindow
{
    [MenuItem("Newton/Setup Build Scenes")]
    public static void Ejecutar()
    {
        var scenes = new EditorBuildSettingsScene[]
        {
            new EditorBuildSettingsScene("Assets/Scenes/MenuPrincipal.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/2da_Ley.unity", true),
            new EditorBuildSettingsScene("Assets/Scenes/3ra_Ley.unity", true)
        };
        EditorBuildSettings.scenes = scenes;
        Debug.Log("Build Scenes configuradas: MenuPrincipal -> 2da_Ley -> 3ra_Ley");
    }
}
