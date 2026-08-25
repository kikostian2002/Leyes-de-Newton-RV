using UnityEngine;

[DefaultExecutionOrder(-150)]
public class FixCarriles : MonoBehaviour
{
    void Awake()
    {
        // Carriles y separadores: solo decorativos, desactivar colliders
        DesactivarCollider("Carril_Azul");
        DesactivarCollider("Carril_Verde");
        DesactivarCollider("Carril_Naranja");
        DesactivarCollider("Separador1");
        DesactivarCollider("Separador2");

        // Bloques: isTrigger = false para que la fisica funcione normal
        // pero no colisionen con los carriles (ya desactivados)
        FixBloque("Bloque_1kg");
        FixBloque("Bloque_3kg");
        FixBloque("Bloque_5kg");

        Debug.Log("FixCarriles: OK - Carriles sin collider, bloques con fisica normal.");
    }

    void DesactivarCollider(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) { Debug.LogWarning("FixCarriles: No encontro " + nombre); return; }
        // Desactivar TODOS los colliders del objeto
        foreach (Collider col in go.GetComponents<Collider>())
            col.enabled = false;
    }

    void FixBloque(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) return;
        foreach (Collider col in go.GetComponents<Collider>())
        {
            col.enabled = true;
            col.isTrigger = false;
        }
        // Asegurar que el Rigidbody no tiene freeze en Z al arrancar
        Rigidbody rb = go.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}
