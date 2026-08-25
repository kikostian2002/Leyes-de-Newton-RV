using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class InstalarVentanas : EditorWindow
{
    [MenuItem("Newton/Instalar Ventanas")]
    public static void Ejecutar()
    {
        Shader urp = Shader.Find("Universal Render Pipeline/Lit");

        // Marco de ventana - gris oscuro
        Material matMarco = new Material(urp);
        matMarco.color = new Color(0.25f, 0.25f, 0.28f);
        AssetDatabase.CreateAsset(matMarco, "Assets/Materials/MatMarcoVentana.mat");

        // Vidrio - azul clarito semitransparente
        Material matVidrio = new Material(urp);
        matVidrio.color = new Color(0.6f, 0.8f, 1f, 0.35f);
        matVidrio.SetFloat("_Surface", 1f);      // Transparent
        matVidrio.SetFloat("_Blend", 0f);
        matVidrio.EnableKeyword("_ALPHABLEND_ON");
        matVidrio.renderQueue = 3000;
        AssetDatabase.CreateAsset(matVidrio, "Assets/Materials/MatVidrioVentana.mat");
        AssetDatabase.SaveAssets();

        // PARED IZQUIERDA (X=-16) - 3 ventanas
        CrearVentana("Ventana_Izq_1", new Vector3(-15.9f, 2.5f, -8),  matMarco, matVidrio, true);
        CrearVentana("Ventana_Izq_2", new Vector3(-15.9f, 2.5f, -14), matMarco, matVidrio, true);
        CrearVentana("Ventana_Izq_3", new Vector3(-15.9f, 2.5f, -20), matMarco, matVidrio, true);

        // PARED DERECHA (X=16) - 3 ventanas
        CrearVentana("Ventana_Der_1", new Vector3(15.9f, 2.5f, -8),   matMarco, matVidrio, true);
        CrearVentana("Ventana_Der_2", new Vector3(15.9f, 2.5f, -14),  matMarco, matVidrio, true);
        CrearVentana("Ventana_Der_3", new Vector3(15.9f, 2.5f, -20),  matMarco, matVidrio, true);

        // PARED FONDO (Z=-23) - 2 ventanas
        CrearVentana("Ventana_Fondo_1", new Vector3(-6f, 2.5f, -22.9f), matMarco, matVidrio, false);
        CrearVentana("Ventana_Fondo_2", new Vector3(6f,  2.5f, -22.9f), matMarco, matVidrio, false);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Ventanas instaladas OK");
    }

    static void CrearVentana(string nombre, Vector3 pos, Material matMarco, Material matVidrio, bool esLateral)
    {
        // Padre vacio
        GameObject padre = new GameObject(nombre);
        padre.transform.position = pos;

        // Dimensiones
        float ancho = esLateral ? 0.15f : 2.5f;
        float alto  = esLateral ? 2.5f  : 0.15f;
        float prof  = esLateral ? 2.5f  : 0.15f;
        float altoPan = esLateral ? 2.5f : 0.15f;
        float anchoPan = esLateral ? 0.12f : 2.5f;

        // Marco superior
        CrearParte(padre, "Marco_Top",    new Vector3(0, 1.1f, 0),
            esLateral ? new Vector3(0.15f,0.12f,2.7f) : new Vector3(2.7f,0.12f,0.15f), matMarco);
        // Marco inferior
        CrearParte(padre, "Marco_Bot",    new Vector3(0,-1.1f, 0),
            esLateral ? new Vector3(0.15f,0.12f,2.7f) : new Vector3(2.7f,0.12f,0.15f), matMarco);
        // Marco izquierdo
        CrearParte(padre, "Marco_Izq",    new Vector3(0, 0,-1.25f),
            esLateral ? new Vector3(0.15f,2.2f,0.12f) : new Vector3(0.12f,2.2f,0.15f), matMarco);
        // Marco derecho
        CrearParte(padre, "Marco_Der",    new Vector3(0, 0, 1.25f),
            esLateral ? new Vector3(0.15f,2.2f,0.12f) : new Vector3(0.12f,2.2f,0.15f), matMarco);

        // Panel de vidrio
        CrearParte(padre, "Vidrio",       Vector3.zero,
            esLateral ? new Vector3(0.06f,2.1f,2.4f) : new Vector3(2.4f,2.1f,0.06f), matVidrio);
    }

    static void CrearParte(GameObject padre, string nombre, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.SetParent(padre.transform);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        go.transform.localRotation = Quaternion.identity;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        var col = go.GetComponent<Collider>();
        if (col != null) col.enabled = false;
    }
}
