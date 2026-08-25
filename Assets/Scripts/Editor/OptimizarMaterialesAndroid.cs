using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering.Universal;

public class OptimizarMaterialesAndroid : EditorWindow
{
    [MenuItem("Newton/Optimizar Materiales Android")]
    public static void Ejecutar()
    {
        int count = 0;

        // Buscar todos los materiales del proyecto
        string[] guids = AssetDatabase.FindAssets("t:Material", new string[]{"Assets/Materials"});
        foreach (var guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null) continue;

            // Solo materiales URP
            if (mat.shader.name.Contains("Universal Render Pipeline"))
            {
                // Desactivar receive shadows en materiales simples decorativos
                // para ahorrar GPU en movil
                if (mat.HasProperty("_ReceiveShadows"))
                {
                    // Mantener sombras solo en suelo y paredes principales
                    bool esSueloOPared = path.Contains("Suelo") ||
                                        path.Contains("Pared") ||
                                        path.Contains("Mesa");
                    if (!esSueloOPared)
                    {
                        mat.SetFloat("_ReceiveShadows", 0f);
                        mat.DisableKeyword("_RECEIVE_SHADOWS_OFF");
                    }
                }

                // Activar GPU Instancing en todos
                mat.enableInstancing = true;

                EditorUtility.SetDirty(mat);
                count++;
            }
        }

        // Optimizar RenderTextures de videos - reducir a 854x480
        OptimizarRenderTexture("Assets/VideoTexture.renderTexture", 854, 480);
        OptimizarRenderTexture("Assets/VideoTexture3raLey.renderTexture", 854, 480);

        // Optimizar texturas de assets importados
        OptimizarTexturas();

        AssetDatabase.SaveAssets();
        Debug.Log("Materiales optimizados: " + count);
        Debug.Log("RenderTextures reducidas a 854x480 para VR Box");
    }

    static void OptimizarRenderTexture(string path, int width, int height)
    {
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
        if (rt == null) { Debug.LogWarning("RenderTexture no encontrada: " + path); return; }
        rt.width = width;
        rt.height = height;
        rt.antiAliasing = 1; // Sin AA en RT para movil
        EditorUtility.SetDirty(rt);
        Debug.Log("RenderTexture optimizada: " + path + " -> " + width + "x" + height);
    }

    static void OptimizarTexturas()
    {
        string[] folders = new string[] {
            "Assets/3D Laboratory Environment with Appratus",
            "Assets/Car9",
            "Assets/Stylized_Astronaut",
            "Assets/UNDERPOLY - Free Hot-Air Balloons"
        };

        int texCount = 0;
        foreach (var folder in folders)
        {
            string[] texGuids = AssetDatabase.FindAssets("t:Texture2D", new string[]{folder});
            foreach (var guid in texGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                // Configurar para Android
                var androidSettings = importer.GetPlatformTextureSettings("Android");
                androidSettings.overridden = true;
                androidSettings.format = TextureImporterFormat.ASTC_6x6; // Buena calidad/compresion
                androidSettings.maxTextureSize = 1024;
                androidSettings.compressionQuality = 50;
                importer.SetPlatformTextureSettings(androidSettings);
                importer.SaveAndReimport();
                texCount++;
            }
        }
        Debug.Log("Texturas optimizadas para Android (ASTC): " + texCount);
    }
}
