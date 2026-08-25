using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class InstalarEntorno2daLey : EditorWindow
{
    [MenuItem("Newton/Instalar Entorno 2da Ley")]
    public static void Ejecutar()
    {
        Shader urp = Shader.Find("Universal Render Pipeline/Lit");

        CrearCubo("ParedFrente2", new Vector3(0,3,3), new Vector3(28,6,0.2f), urp, new Color(0.85f,0.85f,0.85f), false);

        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa2_Izq_1", new Vector3(-10,0,-8),  Vector3.zero, new Vector3(1.5f,1,1.2f));
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa2_Izq_2", new Vector3(-10,0,-15), Vector3.zero, new Vector3(1.5f,1,1.2f));
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa2_Der_1", new Vector3(10,0,-8),   Vector3.zero, new Vector3(1.5f,1,1.2f));
        Poner("6c1097bff3e3b5944b5edd14758d2ea0","Mesa2_Der_2", new Vector3(10,0,-15),  Vector3.zero, new Vector3(1.5f,1,1.2f));

        Poner("f2629ace2826e974393b395f2af2bb50","Est2_Izq_1", new Vector3(-12.5f,0,-6),  new Vector3(0,90,0),  Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Est2_Izq_2", new Vector3(-12.5f,0,-13), new Vector3(0,90,0),  Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Est2_Izq_3", new Vector3(-12.5f,0,-19), new Vector3(0,90,0),  Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Est2_Der_1", new Vector3(12.5f,0,-6),   new Vector3(0,-90,0), Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Est2_Der_2", new Vector3(12.5f,0,-13),  new Vector3(0,-90,0), Vector3.one);
        Poner("f2629ace2826e974393b395f2af2bb50","Est2_Der_3", new Vector3(12.5f,0,-19),  new Vector3(0,-90,0), Vector3.one);

        Poner("00f2ce65178270a459700e0c08c55a4f","Silla2_Izq_1", new Vector3(-10,0,-5),  new Vector3(0,90,0),  Vector3.one);
        Poner("00f2ce65178270a459700e0c08c55a4f","Silla2_Izq_2", new Vector3(-10,0,-12), new Vector3(0,90,0),  Vector3.one);
        Poner("00f2ce65178270a459700e0c08c55a4f","Silla2_Der_1", new Vector3(10,0,-5),   new Vector3(0,-90,0), Vector3.one);
        Poner("00f2ce65178270a459700e0c08c55a4f","Silla2_Der_2", new Vector3(10,0,-12),  new Vector3(0,-90,0), Vector3.one);

        Poner("514ed45cae94daf4dbb5a0b44dc0ec69","LuzT2_1", new Vector3(-6,5.8f,-10), Vector3.zero, Vector3.one);
        Poner("514ed45cae94daf4dbb5a0b44dc0ec69","LuzT2_2", new Vector3(0, 5.8f,-10), Vector3.zero, Vector3.one);
        Poner("514ed45cae94daf4dbb5a0b44dc0ec69","LuzT2_3", new Vector3(6, 5.8f,-10), Vector3.zero, Vector3.one);

        float mY = 0.9f;
        Poner("1836ec5a4a9706d42b8941d84940196f","I2_Beaker1",  new Vector3(-10.8f,mY,-8),  Vector3.zero, Vector3.one);
        Poner("35a0ff405c028a84ea19cdd98c893fd9","I2_Tube1",    new Vector3(-10.2f,mY,-8),  Vector3.zero, Vector3.one);
        Poner("e833bb11c8758f44a98ec0e99fba76d9","I2_Flask1",   new Vector3(-9.5f, mY,-8),  Vector3.zero, Vector3.one);
        Poner("820eb138b931c5e428d3fba6a0c81a0c","I2_Cyl1",    new Vector3(-10.8f,mY,-15), Vector3.zero, Vector3.one);
        Poner("5946c1452d879cf4bb19e57f7179e519","I2_FFlask1",  new Vector3(-10.2f,mY,-15), Vector3.zero, Vector3.one);
        Poner("24c728c68968f6447b856666f27564a5","I2_BeakerW1", new Vector3(9.5f, mY,-8),  Vector3.zero, Vector3.one);
        Poner("35a0ff405c028a84ea19cdd98c893fd9","I2_Tube2",    new Vector3(10.2f,mY,-8),  Vector3.zero, Vector3.one);
        Poner("6a6487b4b31c5b44db6e658d47143b49","I2_TubeRack", new Vector3(10.8f,mY,-8),  Vector3.zero, Vector3.one);
        Poner("98b82dfb9bbe8a04ca7f7f1980e08f8c","I2_Funnel",   new Vector3(9.5f, mY,-15), Vector3.zero, Vector3.one);
        Poner("1836ec5a4a9706d42b8941d84940196f","I2_Beaker2",  new Vector3(10.5f,mY,-15), Vector3.zero, Vector3.one);

        float eY = 1.8f;
        Poner("35a0ff405c028a84ea19cdd98c893fd9","IE2_T1",  new Vector3(-12.5f,eY,-6),  Vector3.zero, Vector3.one);
        Poner("1836ec5a4a9706d42b8941d84940196f","IE2_B1",  new Vector3(-12.5f,eY,-13), Vector3.zero, Vector3.one);
        Poner("820eb138b931c5e428d3fba6a0c81a0c","IE2_C1",  new Vector3(-12.5f,eY,-19), Vector3.zero, Vector3.one);
        Poner("5946c1452d879cf4bb19e57f7179e519","IE2_FF2", new Vector3(12.5f, eY,-6),  Vector3.zero, Vector3.one);
        Poner("e833bb11c8758f44a98ec0e99fba76d9","IE2_Fl2", new Vector3(12.5f, eY,-13), Vector3.zero, Vector3.one);
        Poner("24c728c68968f6447b856666f27564a5","IE2_BW2", new Vector3(12.5f, eY,-19), Vector3.zero, Vector3.one);

        Material matM = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/MatMarcoVentana.mat");
        Material matV = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/MatVidrioVentana.mat");
        if (matM != null && matV != null)
        {
            CrearVentana("V2_Izq1",  new Vector3(-13.9f,2.5f,-8),   matM, matV, true);
            CrearVentana("V2_Izq2",  new Vector3(-13.9f,2.5f,-15),  matM, matV, true);
            CrearVentana("V2_Der1",  new Vector3(13.9f, 2.5f,-8),   matM, matV, true);
            CrearVentana("V2_Der2",  new Vector3(13.9f, 2.5f,-15),  matM, matV, true);
            CrearVentana("V2_Fondo1",new Vector3(-5,    2.5f,-22.9f),matM, matV, false);
            CrearVentana("V2_Fondo2",new Vector3(5,     2.5f,-22.9f),matM, matV, false);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Entorno 2da Ley OK");
    }

    static void CrearCubo(string n, Vector3 p, Vector3 s, Shader sh, Color c, bool col)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = n; go.transform.position = p; go.transform.localScale = s;
        var mat = new Material(sh); mat.color = c;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        if (!col) { var co = go.GetComponent<Collider>(); if (co != null) co.enabled = false; }
    }

    static void Poner(string guid, string nom, Vector3 pos, Vector3 rotE, Vector3 scale)
    {
        string path = AssetDatabase.GUIDToAssetPath(guid);
        if (string.IsNullOrEmpty(path)) { Debug.LogWarning("GUID no encontrado: "+guid); return; }
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (prefab == null) return;
        var go = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
        go.name = nom;
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(rotE));
        go.transform.localScale = scale;
    }

    static void CrearVentana(string nombre, Vector3 pos, Material matM, Material matV, bool esLateral)
    {
        var padre = new GameObject(nombre);
        padre.transform.position = pos;
        CrearParte(padre,"Marco_Top",new Vector3(0,1.1f,0),   esLateral?new Vector3(0.15f,0.12f,2.7f):new Vector3(2.7f,0.12f,0.15f),matM);
        CrearParte(padre,"Marco_Bot",new Vector3(0,-1.1f,0),  esLateral?new Vector3(0.15f,0.12f,2.7f):new Vector3(2.7f,0.12f,0.15f),matM);
        CrearParte(padre,"Marco_Izq",new Vector3(0,0,-1.25f), esLateral?new Vector3(0.15f,2.2f,0.12f):new Vector3(0.12f,2.2f,0.15f),matM);
        CrearParte(padre,"Marco_Der",new Vector3(0,0,1.25f),  esLateral?new Vector3(0.15f,2.2f,0.12f):new Vector3(0.12f,2.2f,0.15f),matM);
        CrearParte(padre,"Vidrio",   Vector3.zero,             esLateral?new Vector3(0.06f,2.1f,2.4f):new Vector3(2.4f,2.1f,0.06f), matV);
    }

    static void CrearParte(GameObject padre, string nom, Vector3 lp, Vector3 sc, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nom; go.transform.SetParent(padre.transform);
        go.transform.localPosition = lp; go.transform.localScale = sc;
        go.transform.localRotation = Quaternion.identity;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        var col = go.GetComponent<Collider>(); if (col != null) col.enabled = false;
    }
}
