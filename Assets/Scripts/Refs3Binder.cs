using UnityEngine;
using System.Collections;

[DefaultExecutionOrder(-90)]
public class Refs3Binder : MonoBehaviour
{
    void Awake()
    {
        // En Awake inmediatamente congelar todo para que no caigan
        CongelarObjeto("Carrito_Azul");
        CongelarObjeto("Carrito_Rojo");
        CongelarObjeto("Astronauta_A");
        CongelarObjeto("Astronauta_B");
        CongelarObjeto("Globo");
    }

    void CongelarObjeto(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) return;
        // Buscar o agregar Rigidbody en raiz
        Rigidbody rb = go.GetComponent<Rigidbody>();
        if (rb == null) rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        // Deshabilitar AstronautPlayer si existe
        foreach (var mono in go.GetComponentsInChildren<MonoBehaviour>())
        {
            string t = mono.GetType().Name;
            if (t == "AstronautPlayer" || t == "AstronautThirdPersonCamera")
                mono.enabled = false;
        }
    }

    void Start() { StartCoroutine(Bind()); }

    IEnumerator Bind()
    {
        yield return new WaitForSeconds(0.3f);

        Est1_Carritos est1 = FindAnyObjectByType<Est1_Carritos>();
        if (est1 != null)
        {
            est1.rbAzul  = ObtenerRB("Carrito_Azul");
            est1.rbRojo  = ObtenerRB("Carrito_Rojo");
            est1.resorte = GameObject.Find("Resorte")?.transform;
            est1.GuardarPosicionesIniciales();
            Debug.Log("Est1 OK azul=" + (est1.rbAzul!=null) + " rojo=" + (est1.rbRojo!=null));
        }

        Est2_Astronautas est2 = FindAnyObjectByType<Est2_Astronautas>();
        if (est2 != null)
        {
            est2.rbA = ObtenerRB("Astronauta_A");
            est2.rbB = ObtenerRB("Astronauta_B");
            est2.GuardarPosicionesIniciales();
            Debug.Log("Est2 OK A=" + (est2.rbA!=null) + " B=" + (est2.rbB!=null));
        }

        Est3_Globo est3 = FindAnyObjectByType<Est3_Globo>();
        if (est3 != null)
        {
            est3.rbGlobo = ObtenerRB("Globo");
            est3.GuardarPosicionesIniciales();
            Debug.Log("Est3 OK globo=" + (est3.rbGlobo!=null));
        }

        GM3 gm = GetComponent<GM3>();
        if (gm != null) { gm.est1=est1; gm.est2=est2; gm.est3=est3; }
        Debug.Log("Refs3Binder OK");
        Destroy(this);
    }

    Rigidbody ObtenerRB(string nombre)
    {
        GameObject go = GameObject.Find(nombre);
        if (go == null) return null;
        Rigidbody rb = go.GetComponent<Rigidbody>();
        if (rb == null) rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezeAll;
        return rb;
    }
}
