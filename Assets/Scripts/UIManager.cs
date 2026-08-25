using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI textFuerza, textMasa, textAceleracion, textVelocidad, textDistancia, textTimer;
    public GameObject panelFase;
    public TextMeshProUGUI textTituloFase, textDescripcionFase;
    public Button botonAvanzar;
    public Button botonYaExplore;
    public GameObject panelObservacion; public TextMeshProUGUI textObservacion;
    public GameObject panelReflexion;  public TextMeshProUGUI textReflexion;
    public GameObject panelEvaluacion; public TextMeshProUGUI textDesafio, textFeedback;
    public TextMeshProUGUI[] checksDesafios;
    public GameObject panelInstruccion; public TextMeshProUGUI textInstruccion;

    static bool VRActivo => UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;

    void Start() { OcultarTodo(); }
    void SetGO(GameObject go, bool v) { if (go != null) go.SetActive(v); }

    void OcultarTodo()
    {
        SetGO(panelFase, false); SetGO(panelObservacion, false);
        SetGO(panelReflexion, false); SetGO(panelEvaluacion, false); SetGO(panelInstruccion, false);
        if (botonYaExplore != null) botonYaExplore.gameObject.SetActive(false);
    }

    public void OcultarQuiz() { SetGO(panelEvaluacion, false); }

    public void MostrarExploracion()
    {
        OcultarTodo();
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        SetGO(panelFase, true);
        if (textTituloFase != null) textTituloFase.text = "Bienvenido al Laboratorio";
        if (textDescripcionFase != null)
        {
            if (VRActivo)
                textDescripcionFase.text = "3 bloques con masas distintas:\nRojo = 1 kg  |  Verde = 3 kg  |  Azul = 5 kg\n\nCONTROLES (VR):\nMira el bloque y hace clic para seleccionarlo\nClic de nuevo (mirandolo) para\nempezar a cargar fuerza - sube sola\nClic otra vez para aplicarla\n\nExplora y experimenta libremente.\nCuando termines usa el boton verde de abajo.";
            else
                textDescripcionFase.text = "3 bloques con masas distintas:\nRojo = 1 kg  |  Verde = 3 kg  |  Azul = 5 kg\n\nCONTROLES:\nWASD = moverse\nMOUSE = girar camara\nESC = liberar / bloquear cursor\nCLIC en bloque = seleccionarlo\nESPACIO mantener = acumular fuerza\nESPACIO soltar = aplicar fuerza\n\nExplora y experimenta libremente.\nCuando termines usa el boton verde de abajo.";
        }
        if (botonAvanzar != null)
        {
            var bt = botonAvanzar.GetComponentInChildren<TextMeshProUGUI>();
            if (bt != null) bt.text = "Entendido, explorar";
            botonAvanzar.onClick.RemoveAllListeners();
            botonAvanzar.onClick.AddListener(OnBotonEntendido);
        }
    }

    void OnBotonEntendido()
    {
        SetGO(panelFase, false);
        if (botonYaExplore != null) botonYaExplore.gameObject.SetActive(true);
        if (VRActivo) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        else { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
    }

    public void OnBotonYaExplore()
    {
        if (botonYaExplore != null) botonYaExplore.gameObject.SetActive(false);
        if (GameManager.Instance != null) GameManager.Instance.TerminarExploracion();
    }

    public void MostrarTeoria()
    {
        OcultarTodo();
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
        SetGO(panelReflexion, true);
        if (textReflexion != null)
            textReflexion.text = "SEGUNDA LEY DE NEWTON\n\nF = m x a          a = F / m\n\nCon la MISMA fuerza aplicada:\nBloque 1 kg -> aceleracion ALTA\nBloque 3 kg -> aceleracion MEDIA\nBloque 5 kg -> aceleracion BAJA\n\nEjemplo con F = 30 N:\na(1kg) = 30/1 = 30 m/s2\na(3kg) = 30/3 = 10 m/s2\na(5kg) = 30/5 =  6 m/s2\n\nA mayor masa -> menor aceleracion.\nA mayor fuerza -> mayor aceleracion.";
    }

    public void OnBotonReflexionContinuar()
    {
        SetGO(panelReflexion, false);
        if (GameManager.Instance != null) GameManager.Instance.IniciarQuiz();
    }

    public void MostrarQuiz()
    {
        OcultarTodo();
        if (VRActivo) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
        else { Cursor.lockState = CursorLockMode.Locked; Cursor.visible = false; }
        SetGO(panelEvaluacion, true);
        ActualizarChecksDesafios(false, false, false);
    }

    void AsegurarChecks()
    {
        if (checksDesafios != null && checksDesafios.Length == 3 && checksDesafios[0] != null) return;
        if (panelEvaluacion == null) return;
        var nuevos = new TextMeshProUGUI[3];
        bool completo = true;
        for (int i = 0; i < 3; i++)
        {
            var t = panelEvaluacion.transform.Find("DesafioCheck" + i);
            if (t == null) { completo = false; continue; }
            nuevos[i] = t.GetComponent<TextMeshProUGUI>();
            if (nuevos[i] == null) completo = false;
        }
        if (completo) checksDesafios = nuevos;
    }

    public void ActualizarChecksDesafios(bool d1, bool d2, bool d3)
    {
        AsegurarChecks();
        if (checksDesafios == null) return;
        bool[] estados = { d1, d2, d3 };
        for (int i = 0; i < checksDesafios.Length && i < estados.Length; i++)
        {
            if (checksDesafios[i] == null) continue;
            checksDesafios[i].text = estados[i] ? "Completado" : "Pendiente";
            checksDesafios[i].color = estados[i] ? new Color(0.3f, 1f, 0.4f) : new Color(1f, 0.6f, 0.3f);
        }
    }

    public void MostrarFeedbackQuiz(string msg)
    {
        if (textFeedback == null) return;
        textFeedback.text = msg;
        StartCoroutine(LimpiarTexto(textFeedback, 4f));
    }

    public void ActualizarHUD(float f, float m, float a, float v, float d)
    {
        if (textFuerza != null) textFuerza.text = "Fuerza: " + f.ToString("F1") + " N";
        if (textMasa != null) textMasa.text = "Masa: " + m.ToString("F1") + " kg";
        if (textAceleracion != null) textAceleracion.text = "Acel: " + Mathf.Abs(a).ToString("F2") + " m/s2";
        if (textVelocidad != null) textVelocidad.text = "Vel: " + v.ToString("F2") + " m/s";
        if (textDistancia != null) textDistancia.text = "Dist: " + d.ToString("F2") + " m";
    }

    public void MostrarResultadoBloque(float masa, float fuerza)
    {
        if (panelObservacion == null) return;
        SetGO(panelObservacion, true);
        if (textObservacion != null)
            textObservacion.text = "Resultado:\nMasa: " + masa + " kg\nFuerza: " + fuerza.ToString("F1") + " N\na = F/m = " + (fuerza / masa).ToString("F2") + " m/s2";
        StartCoroutine(OcultarDespues(panelObservacion, 5f));
    }

    IEnumerator OcultarDespues(GameObject obj, float t) { yield return new WaitForSeconds(t); SetGO(obj, false); }
    IEnumerator LimpiarTexto(TextMeshProUGUI txt, float t) { yield return new WaitForSeconds(t); if (txt != null) txt.text = ""; }
}
