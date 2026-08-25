using UnityEngine;

// Objeto que se empuja sobre una superficie con friccion propia.
// friccion = 0 -> Primera Ley "pura": no se detiene solo, rebota entre los
// limites del carril y sigue moviendose (a menos que algo mas lo frene -
// en este caso, las "paredes" invisibles del carril).
// friccion > 0 -> se va frenando gradualmente en cada tramo hasta detenerse.
public class ObjetoModulo1 : MonoBehaviour
{
    public string nombreSuperficie = "Rugosa";
    [Range(0f, 3f)] public float friccion = 1.2f;
    [Tooltip("Cuanto puede alejarse (hacia -Z) antes de rebotar")]
    public float limiteRecorrido = 7f;
    [Tooltip("Cuanto puede volver (hacia +Z, hacia la camara) antes de rebotar de nuevo")]
    public float margenVuelta = 1f;

    Rigidbody rb;
    bool seleccionado = false;
    bool enMovimiento = false;
    bool yaReporto = false;

    Vector3 posicionInicial;
    float tiempoInicioMov;
    float velocidadEscalar = 0f;
    Vector3 direccionMovimiento = Vector3.back;

    public float VelocidadActual => velocidadEscalar;
    public float VelocidadMaxima { get; private set; }
    public float DistanciaRecorrida { get; private set; } // acumulada, incluye rebotes
    public float TiempoEnMovimiento { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        posicionInicial = transform.position;
    }

    void FixedUpdate()
    {
        if (velocidadEscalar > VelocidadMaxima) VelocidadMaxima = velocidadEscalar;
        if (!enMovimiento) return;

        Vector3 desplazamiento = direccionMovimiento * velocidadEscalar * Time.fixedDeltaTime;
        Vector3 nuevaPos = transform.position + desplazamiento;

        float zLejos = posicionInicial.z - limiteRecorrido;
        float zCerca = posicionInicial.z + margenVuelta;

        if (nuevaPos.z <= zLejos)
        {
            nuevaPos.z = zLejos;
            direccionMovimiento = Vector3.forward; // rebota, ahora va hacia la camara
        }
        else if (nuevaPos.z >= zCerca)
        {
            nuevaPos.z = zCerca;
            direccionMovimiento = Vector3.back; // rebota, vuelve a alejarse
        }

        DistanciaRecorrida += desplazamiento.magnitude;
        TiempoEnMovimiento = Time.time - tiempoInicioMov;
        rb.MovePosition(nuevaPos);

        if (friccion > 0f)
        {
            velocidadEscalar = Mathf.Max(0f, velocidadEscalar - friccion * Time.fixedDeltaTime);
            if (velocidadEscalar <= 0.01f)
            {
                velocidadEscalar = 0f;
                Detenerse();
            }
        }
        // friccion == 0 -> nunca se frena solo, rebota indefinidamente.
    }

    public void AplicarEmpuje(float fuerza)
    {
        float factorEficiencia = 1f / (1f + friccion * 0.6f);
        velocidadEscalar = fuerza * 0.2f * factorEficiencia;
        direccionMovimiento = Vector3.back;
        enMovimiento = true;
        yaReporto = false;
        tiempoInicioMov = Time.time;
        DistanciaRecorrida = 0f;
        TiempoEnMovimiento = 0f;
    }

    void Detenerse()
    {
        enMovimiento = false;
        if (!yaReporto)
        {
            yaReporto = true;
            var gm = FindAnyObjectByType<GM1>();
            if (gm != null) gm.ReportarExperimento(nombreSuperficie, DistanciaRecorrida, TiempoEnMovimiento, friccion);
        }
    }

    public void Seleccionar(bool sel)
    {
        seleccionado = sel;
        var r = GetComponent<Renderer>();
        if (r != null) r.material.color = sel ? new Color(1f, 0.9f, 0.2f) : new Color(1f, 0.3f, 0.2f);
    }

    public void Reiniciar()
    {
        velocidadEscalar = 0f;
        direccionMovimiento = Vector3.back;
        rb.position = posicionInicial;
        transform.position = posicionInicial;
        enMovimiento = false;
        yaReporto = false;
        DistanciaRecorrida = 0f;
        TiempoEnMovimiento = 0f;
        VelocidadMaxima = 0f;
    }
}
