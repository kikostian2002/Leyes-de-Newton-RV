using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class InstalarEntorno3 : EditorWindow
{
    [MenuItem("Newton/Instalar Entorno Lab")]
    public static void Ejecutar()
    {
        string[] eliminar = {
            "Lab_Suelo","Lab_Techo","Lab_Pared_Izq","Lab_Pared_Der","Lab_Pared_Fondo",
            "Lab_Pared_Izq_1","Lab_Pared_Der_1","Lab_Pared_Fondo_1","Lab_Pared_Fondo_2","Lab_Pared_Frente",
            "Lab_Pilar_1","Lab_Pilar_2","Lab_Pilar_Esq1","Lab_Pilar_Esq2",
            "Mesa_Est1","Mesa_Est2","Mesa_Est3","Mesa_Est1_A","Mesa_Est1_B",
            "Mesa_Est2_A","Mesa_Est2_B","Mesa_Est3_A","Mesa_Est3_B",
            "Estante_1","Estante_2","Estante_Izq_1","Estante_Izq_2","Estante_Izq_3",
            "Estante_Der_1","Estante_Der_2","Estante_Der_3",
            "Silla_1","Silla_2","Silla_3",
            "Beaker_1","BeakerW_1","Flask_1","Grad_1","FlorFlask_1","Tube_1","Stand_1",
            "Beaker_E1","Tube_E1","Grad_E1","Flask_E1","Flask_E2","FlorFlask_E1","BeakerW_E1",
            "LuzTecho_1","LuzTecho_2","LuzTecho_3",
            "Suelo","ParedIzquierda","ParedDerecha","ParedFondo","Techo","ParedFrente",
            "Separador_1_2","Separador_2_3","Estacion1_Base","Estacion2_Base","Estacion3_Base"
        };
        foreach (var n in eliminar)
        { var g = GameObject.Find(n); if (g != null) Undo.DestroyObjectImmediate(g); }

        Shader urp = Shader.Find("Universal Render Pipeline/Lit");

        // Suelo - color crema claro como lab
        CrearCubo("Suelo", new Vector3(0,-0.1f,-10), new Vector3(32,0.2f,45), urp, new Color(0.88f,0.88f,0.82f), true);
        // Techo - blanco
        CrearCubo("Techo", new Vector3(0,6,-10), new Vector3(32,0.2f,45), urp, new Color(0.92f,0.92f,0.92f), false);
        // Paredes - blanco hueso
        CrearCubo("ParedIzquierda", new Vector3(-16,3,-10), new Vector3(0.2f,6,45), urp, new Color(0.85f,0.85f,0.85f), true);
        CrearCubo("ParedDerecha",   new Vector3(16,3,-10),  new Vector3(0.2f,6,45), urp, new Color(0.85f,0.85f,0.85f), true);
        CrearCubo("ParedFondo",     new Vector3(0,3,-33),   new Vector3(32,6,0.2f), urp, new Color(0.85f,0.85f,0.85f), true);
        CrearCubo("ParedFrente",    new Vector3(0,3,2),     new Vector3(32,6,0.2f), urp, new Color(0.85f,0.85f,0.85f), false);

        // Pilares del lab
        Poner("60c0a2b3e3b0b41429758d604a4bac5c","Lab_Pilar_1", new Vector3(-5,0,-10), Vector3.zero, new Vector3(0.9f,1,0.9f));
        Poner("60c0a2b3e3b0b41429758d604a4bac5c","Lab_Pilar_2", new Vector3(5,0,-10),  Vector3.zero, new Vector3(0.9f,1,0.9f));

        // Mesas
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa_Est1_A", new Vector3(-13,0,-20), Vector3.zero, new Vector3(1.5f,1,1));
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa_Est1_B", new Vector3(-8, 0,-20), Vector3.zero, Vector3.one);
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa_Est2_A", new Vector3(-2, 0,-20), Vector3.zero, Vector3.one);
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa_Est2_B", new Vector3(2,  0,-20), Vector3.zero, Vector3.one);
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa_Est3_A", new Vector3(8,  0,-20), Vector3.zero, Vector3.one);
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa_Est3_B", new Vector3(13, 0,-20), Vector3.zero, new Vector3(1.5f,1,1));

        // Estantes en paredes
        Poner("f2629ace2826e974393b395f2af2bb50","Estante_Izq_1", new Vector3(-14.5f,0,-8),  new Vector3(0,90,0),  Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Estante_Izq_2", new Vector3(-14.5f,0,-16), new Vector3(0,90,0),  Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Estante_Izq_3", new Vector3(-14.5f,0,-24), new Vector3(0,90,0),  Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Estante_Der_1", new Vector3(14.5f,0,-8),   new Vector3(0,-90,0), Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Estante_Der_2", new Vector3(14.5f,0,-16),  new Vector3(0,-90,0), Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Estante_Der_3", new Vector3(14.5f,0,-24),  new Vector3(0,-90,0), Vector3.one);

        // Sillas
        Poner("00f2ce65178270a459700e0c08c55a4f","Silla_1", new Vector3(-11,0,-6), new Vector3(0,180,0), Vector3.one);
        Poner("00f2ce65178270a459700e0c08c55a4f","Silla_2", new Vector3(0,  0,-6), new Vector3(0,180,0), Vector3.one);
        Poner("00f2ce65178270a459700e0c08c55a4f","Silla_3", new Vector3(11, 0,-6), new Vector3(0,180,0), Vector3.one);

        // Instrumentos en mesas
        float mY = 0.9f;
        Poner("1836ec5a4a9706d42b8941d84940196f","Beaker_1",    new Vector3(-13,mY,-20), Vector3.zero, Vector3.one);
        Poner("24c728c68968f6447b856666f27564a5","BeakerW_1",   new Vector3(-12,mY,-20), Vector3.zero, Vector3.one);
        Poner("e833bb11c8758f44a98ec0e99fba76d9","Flask_1",     new Vector3(-8, mY,-20), Vector3.zero, Vector3.one);
        Poner("5a995f9fd8fafcf479304ec16ce9c299","Stand_1",     new Vector3(-7, mY,-20), Vector3.zero, Vector3.one);
        Poner("820eb138b931c5e428d3fba6a0c81a0c","Grad_1",      new Vector3(2,  mY,-20), Vector3.zero, Vector3.one);
        Poner("5946c1452d879cf4bb19e57f7179e519","FlorFlask_1", new Vector3(8,  mY,-20), Vector3.zero, Vector3.one);
        Poner("35a0ff405c028a84ea19cdd98c893fd9","Tube_1",      new Vector3(13, mY,-20), Vector3.zero, Vector3.one);

        // Instrumentos en estantes
        float eY = 1.8f;
        Poner("1836ec5a4a9706d42b8941d84940196f","Beaker_E1",    new Vector3(-14.5f,eY,-8),  Vector3.zero, Vector3.one);
        Poner("35a0ff405c028a84ea19cdd98c893fd9","Tube_E1",      new Vector3(-14.5f,eY,-16), Vector3.zero, Vector3.one);
        Poner("e833bb11c8758f44a98ec0e99fba76d9","Flask_E2",     new Vector3(-14.5f,eY,-24), Vector3.zero, Vector3.one);
        Poner("820eb138b931c5e428d3fba6a0c81a0c","Grad_E1",      new Vector3(14.5f,eY,-8),   Vector3.zero, Vector3.one);
        Poner("5946c1452d879cf4bb19e57f7179e519","FlorFlask_E1", new Vector3(14.5f,eY,-16),  Vector3.zero, Vector3.one);
        Poner("24c728c68968f6447b856666f27564a5","BeakerW_E1",   new Vector3(14.5f,eY,-24),  Vector3.zero, Vector3.one);

        // Luces de techo
        Poner("514ed45cae94daf4dbb5a0b44dc0ec69","LuzTecho_1", new Vector3(-8,5.8f,-10), Vector3.zero, Vector3.one);
        Poner("514ed45cae94daf4dbb5a0b44dc0ec69","LuzTecho_2", new Vector3(0, 5.8f,-10), Vector3.zero, Vector3.one);
        Poner("514ed45cae94daf4dbb5a0b44dc0ec69","LuzTecho_3", new Vector3(8, 5.8f,-10), Vector3.zero, Vector3.one);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Entorno Lab OK");
    }

    static void CrearCubo(string nombre, Vector3 pos, Vector3 scale, Shader shader, Color color, bool mantenerCollider)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.position = pos;
        go.transform.localScale = scale;
        var mat = new Material(shader);
        mat.color = color;
        mat.SetFloat("_Smoothness", 0.3f);
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!mantenerCollider)
        {
            var col = go.GetComponent<Collider>();
            if (col != null) col.enabled = false;
        }
    }

    static void Poner(string guid, string nom, Vector3 pos, Vector3 rotE, Vector3 scale)
    {
        string path = AssetDatabase.GUIDToAssetPath(guid);
        if (string.IsNullOrEmpty(path)) { Debug.LogWarning("GUID no encontrado: "+guid); return; }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) { Debug.LogWarning("Prefab null: "+path); return; }
        var go = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        go.name = nom;
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(rotE));
        go.transform.localScale = scale;
    }
}
