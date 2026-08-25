using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class ExperimentoController1 : MonoBehaviour
{
    public Slider barraFuerza;
    public TextMeshProUGUI textFuerzaNum;
    public TextMeshProUGUI textSuperficie, textDistancia, textVelocidad, textVelocidadMax;
    public float fuerzaMaxima = 30f;
    public float velocidadAcumulacion = 15f;

    ObjetoModulo1 seleccionado;
    float fuerzaAcumulada = 0f;
    bool acumulando = false;
    float tiempoInicioCargaVR = 0f;

    void Update()
    {
        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;
        if (vrActivo) ActualizarVR();
        else ActualizarPC();

        ActualizarHUD();
    }

    void ActualizarHUD()
    {
        if (seleccionado == null)
        {
            if (textSuperficie != null) textSuperficie.text = "Superficie: -";
            if (textDistancia != null) textDistancia.text = "Distancia: 0.0 m";
            if (textVelocidad != null) textVelocidad.text = "Velocidad: 0.0 m/s";
            if (textVelocidadMax != null) textVelocidadMax.text = "Vel. maxima: 0.0 m/s";
            return;
        }
        if (textSuperficie != null) textSuperficie.text = "Superficie: " + seleccionado.nombreSuperficie;
        if (textDistancia != null) textDistancia.text = "Distancia: " + seleccionado.DistanciaRecorrida.ToString("F1") + " m";
        if (textVelocidad != null) textVelocidad.text = "Velocidad: " + seleccionado.VelocidadActual.ToString("F1") + " m/s";
        if (textVelocidadMax != null) textVelocidadMax.text = "Vel. maxima: " + seleccionado.VelocidadMaxima.ToString("F1") + " m/s";
    }

    void ActualizarPC()
    {
        if (seleccionado == null) return;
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
        if (seleccionado == null || Mouse.current == null || Camera.main == null) return;
        bool clic = Mouse.current.leftButton.wasPressedThisFrame;

        if (!acumulando)
        {
            if (clic && MirandoAlSeleccionado())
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

    bool MirandoAlSeleccionado()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 20f))
            return hit.collider.GetComponent<ObjetoModulo1>() == seleccionado;
        return false;
    }

    void AplicarVisualCarga()
    {
        float norm = fuerzaAcumulada / fuerzaMaxima;
        if (barraFuerza != null) barraFuerza.value = norm;
        if (textFuerzaNum != null) textFuerzaNum.text = ((int)fuerzaAcumulada) + " N";
    }

    void AplicarFuerzaFinal()
    {
        if (seleccionado == null) return;
        seleccionado.AplicarEmpuje(fuerzaAcumulada);
        if (GM1.Instance != null)
            GM1.Instance.RegistrarEmpuje(seleccionado.nombreSuperficie);
        fuerzaAcumulada = 0f;
        if (barraFuerza != null) barraFuerza.value = 0f;
        if (textFuerzaNum != null) textFuerzaNum.text = "0 N";
    }

    public void SeleccionarObjeto(ObjetoModulo1 obj)
    {
        if (seleccionado == obj) return;
        if (seleccionado != null) seleccionado.Seleccionar(false);
        seleccionado = obj;
        if (seleccionado != null) seleccionado.Seleccionar(true);
        acumulando = false;
        fuerzaAcumulada = 0f;
        if (barraFuerza != null) barraFuerza.value = 0f;
        if (textFuerzaNum != null) textFuerzaNum.text = "0 N";
    }

    // Se llama al cambiar de fase (Teoria, Desafios) para que no quede
    // "pegada" la seleccion de la Exploracion libre anterior.
    public void LimpiarSeleccion()
    {
        if (seleccionado != null) seleccionado.Seleccionar(false);
        seleccionado = null;
        acumulando = false;
        fuerzaAcumulada = 0f;
        if (barraFuerza != null) barraFuerza.value = 0f;
        if (textFuerzaNum != null) textFuerzaNum.text = "0 N";
    }

    public void ReiniciarTodos()
    {
        foreach (var o in FindObjectsByType<ObjetoModulo1>(FindObjectsSortMode.None))
            o.Reiniciar();
        acumulando = false;
        fuerzaAcumulada = 0f;
        if (barraFuerza != null) barraFuerza.value = 0f;
        if (textFuerzaNum != null) textFuerzaNum.text = "0 N";
    }
}
