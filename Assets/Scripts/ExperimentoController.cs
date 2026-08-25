using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class ExperimentoController : MonoBehaviour
{
    [Header("Bloques")]
    public BloqueController bloque1kg;
    public BloqueController bloque3kg;
    public BloqueController bloque5kg;

    [Header("UI")]
    public Slider barraFuerza;
    public UIManager uiManager;
    public TextMeshProUGUI textFuerzaNum;

    [Header("Vector")]
    public VectorFuerzaController vectorFuerza;

    [Header("Config")]
    public float fuerzaMaxima = 50f;
    public float velocidadAcumulacion = 25f;

    private BloqueController bloqueSeleccionado;
    public BloqueController BloqueSeleccionado => bloqueSeleccionado;

    private float fuerzaAcumulada = 0f;
    private bool acumulando = false;
    private bool interaccionHabilitada = false;

    private float tiempoInicioCargaVR = 0f;

    private Vector3 pos1kg, pos3kg, pos5kg;

    void Start()
    {
        if (bloque1kg != null) pos1kg = bloque1kg.transform.position;
        if (bloque3kg != null) pos3kg = bloque3kg.transform.position;
        if (bloque5kg != null) pos5kg = bloque5kg.transform.position;
        ActualizarBarra(0f);
    }

    void Update()
    {
        if (!interaccionHabilitada || bloqueSeleccionado == null) return;

        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;

        if (vrActivo) ActualizarVR();
        else ActualizarPC();

        if (uiManager != null && bloqueSeleccionado != null)
            uiManager.ActualizarHUD(
                bloqueSeleccionado.FuerzaAplicada,
                bloqueSeleccionado.masa,
                bloqueSeleccionado.Aceleracion,
                bloqueSeleccionado.Velocidad,
                bloqueSeleccionado.DistanciaRecorrida);
    }

    void ActualizarPC()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.spaceKey.isPressed)
        {
            acumulando = true;
            fuerzaAcumulada = Mathf.Min(fuerzaAcumulada + velocidadAcumulacion * Time.deltaTime, fuerzaMaxima);
            AplicarVisualCarga();
        }

        if (kb.spaceKey.wasReleasedThisFrame && acumulando)
        {
            acumulando = false;
            AplicarFuerzaFinal();
        }
    }

    void ActualizarVR()
    {
        if (Mouse.current == null || Camera.main == null) return;

        bool clic = Mouse.current.leftButton.wasPressedThisFrame;

        if (!acumulando)
        {
            if (clic && MirandoAlBloqueSeleccionado())
            {
                acumulando = true;
                fuerzaAcumulada = 0f;
                tiempoInicioCargaVR = Time.time;
            }
            return;
        }

        float transcurrido = Time.time - tiempoInicioCargaVR;
        fuerzaAcumulada = Mathf.Min(transcurrido * velocidadAcumulacion, fuerzaMaxima);
        AplicarVisualCarga();

        if (clic)
        {
            acumulando = false;
            AplicarFuerzaFinal();
        }
    }

    bool MirandoAlBloqueSeleccionado()
    {
        if (bloqueSeleccionado == null || Camera.main == null) return false;
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 15f))
            return hit.collider.GetComponent<BloqueController>() == bloqueSeleccionado;
        return false;
    }

    void AplicarVisualCarga()
    {
        float norm = fuerzaAcumulada / fuerzaMaxima;
        ActualizarBarra(norm);
        if (vectorFuerza != null) vectorFuerza.SetFuerza(norm);
        if (textFuerzaNum != null) textFuerzaNum.text = ((int)fuerzaAcumulada) + " N";
    }

    void AplicarFuerzaFinal()
    {
        bloqueSeleccionado.AplicarFuerza(fuerzaAcumulada);
        if (uiManager != null)
            uiManager.MostrarResultadoBloque(bloqueSeleccionado.masa, fuerzaAcumulada);
        var ev = GetComponent<EvaluacionController>();
        if (ev != null) ev.RegistrarExperimento(fuerzaAcumulada);
        fuerzaAcumulada = 0f;
        ActualizarBarra(0f);
        if (vectorFuerza != null) vectorFuerza.SetFuerza(0f);
        if (textFuerzaNum != null) textFuerzaNum.text = "0 N";
    }

    public void SeleccionarBloque(int indice)
    {
        if (bloque1kg != null) bloque1kg.Seleccionar(false);
        if (bloque3kg != null) bloque3kg.Seleccionar(false);
        if (bloque5kg != null) bloque5kg.Seleccionar(false);
        bloqueSeleccionado = indice == 1 ? bloque1kg : indice == 2 ? bloque3kg : bloque5kg;
        if (bloqueSeleccionado != null)
        {
            bloqueSeleccionado.Seleccionar(true);
            if (vectorFuerza != null) vectorFuerza.SetBloque(bloqueSeleccionado);
        }
        acumulando = false;
        fuerzaAcumulada = 0f;
        ActualizarBarra(0f);
        if (vectorFuerza != null) vectorFuerza.SetFuerza(0f);
        if (textFuerzaNum != null) textFuerzaNum.text = "0 N";
    }

    public void ReiniciarBloques()
    {
        if (bloque1kg != null) bloque1kg.Reiniciar(pos1kg);
        if (bloque3kg != null) bloque3kg.Reiniciar(pos3kg);
        if (bloque5kg != null) bloque5kg.Reiniciar(pos5kg);
        acumulando = false;
        fuerzaAcumulada = 0f;
        ActualizarBarra(0f);
        if (vectorFuerza != null) vectorFuerza.SetFuerza(0f);
        if (textFuerzaNum != null) textFuerzaNum.text = "0 N";
    }

    public void HabilitarInteraccion(bool estado) { interaccionHabilitada = estado; }

    void ActualizarBarra(float v) { if (barraFuerza != null) barraFuerza.value = v; }
}
