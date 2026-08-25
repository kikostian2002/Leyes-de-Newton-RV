using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BloqueController : MonoBehaviour
{
    public float masa = 1f;
    public bool estaSeleccionado = false;

    private Rigidbody rb;
    private Vector3 posicionInicial;
    private Renderer rend;
    private Color colorOriginal;
    private static readonly Color colorSel = new Color(1f, 1f, 0f);

    public float Velocidad => rb != null ? rb.linearVelocity.magnitude : 0f;
    // Antes se calculaba frame a frame (Δv/Δt), lo que la hacia existir un
    // solo instante fisico tras el impulso - facil de "perderse" al leerla.
    // Ahora se calcula directo con F = m.a en el momento del empuje y
    // queda guardada hasta el proximo empuje o reinicio.
    public float Aceleracion { get; private set; }
    public float DistanciaRecorrida { get; private set; }
    public float FuerzaAplicada { get; private set; }

    private bool enMovimiento = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = masa;
        posicionInicial = transform.position;
        rend = GetComponent<Renderer>();
        if (rend != null) colorOriginal = rend.material.color;
    }

    void FixedUpdate()
    {
        if (!enMovimiento) return;
        DistanciaRecorrida = Mathf.Abs(transform.position.z - posicionInicial.z);
    }

    public void AplicarFuerza(float fuerza)
    {
        FuerzaAplicada = fuerza;
        Aceleracion = masa > 0f ? fuerza / masa : 0f;
        rb.AddForce(Vector3.back * fuerza, ForceMode.Impulse);
        enMovimiento = true;
        posicionInicial = transform.position;
        DistanciaRecorrida = 0f;
    }

    public void Seleccionar(bool estado)
    {
        estaSeleccionado = estado;
        if (rend != null)
            rend.material.color = estado ? colorSel : colorOriginal;
    }

    public void Reiniciar(Vector3 pos)
    {
        if (rb == null) return;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = pos;
        posicionInicial = pos;
        DistanciaRecorrida = 0f;
        Aceleracion = 0f;
        FuerzaAplicada = 0f;
        enMovimiento = false;
    }
}
