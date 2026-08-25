using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class UI3Manager : MonoBehaviour
{
    public static UI3Manager Instance { get; private set; }

    [HideInInspector] public GameObject panelHipotesis;
    [HideInInspector] public GameObject panelExploracion;
    [HideInInspector] public GameObject panelObservacion;
    [HideInInspector] public GameObject panelReflexion;
    [HideInInspector] public GameObject panelEvaluacion;
    [HideInInspector] public GameObject panelResultadoEst;
    [HideInInspector] public TextMeshProUGUI textResultadoEst;
    [HideInInspector] public TextMeshProUGUI textObservacion;
    [HideInInspector] public TextMeshProUGUI textReflexion;
    [HideInInspector] public TextMeshProUGUI textEvaluacion;
    [HideInInspector] public TextMeshProUGUI textFeedbackEval;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    void Start() { OcultarTodo(); }

    void SetGO(GameObject go, bool v) { if (go != null) go.SetActive(v); }
    void OcultarTodo()
    {
        SetGO(panelHipotesis, false); SetGO(panelExploracion, false);
        SetGO(panelObservacion, false); SetGO(panelReflexion, false);
        SetGO(panelEvaluacion, false); SetGO(panelResultadoEst, false);
    }
    void CursorLibre() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }

    public void MostrarHipotesis() { OcultarTodo(); CursorLibre(); SetGO(panelHipotesis, true); }

    public void MostrarExploracion() { OcultarTodo(); CursorLibre(); SetGO(panelExploracion, true); }

    // Cierra el popup de resultado manualmente (boton "Continuar").
    public void OcultarResultadoEst() { SetGO(panelResultadoEst, false); }

    public void MostrarResultadoEst1(float fuerza, float masaAzul, float masaRojo)
    {
        SetGO(panelResultadoEst, true);
        float vA = fuerza / masaAzul;
        float vB = fuerza / masaRojo;
        if (textResultadoEst != null)
            textResultadoEst.text =
                "ESTACION 1 - Carritos\n\n" +
                "F Accion = F Reaccion\n" +
                "Ambas fuerzas son IGUALES\n\n" +
                "Carro AZUL (" + masaAzul + " kg):\n" +
                "  a = " + vA.ToString("F1") + " m/s2\n\n" +
                "Carro ROJO (" + masaRojo + " kg):\n" +
                "  a = " + vB.ToString("F1") + " m/s2\n\n" +
                "El azul es mas rapido porque\ntiene menor masa.";
        StartCoroutine(OcultarDespues(panelResultadoEst, 20f));
    }

    public void MostrarResultadoEst2(float fuerza)
    {
        SetGO(panelResultadoEst, true);
        if (textResultadoEst != null)
            textResultadoEst.text =
                "ESTACION 2 - Astronautas\n\n" +
                "F Accion = F Reaccion\n\n" +
                "Astronauta BLANCO empu ja\nal astronauta NARANJA.\n\n" +
                "El astronauta NARANJA empu ja\ncon la misma fuerza al BLANCO.\n\n" +
                "Fuerzas iguales, opuestas,\nen cuerpos distintos.";
        StartCoroutine(OcultarDespues(panelResultadoEst, 20f));
    }

    public void MostrarResultadoEst3(float fuerza)
    {
        SetGO(panelResultadoEst, true);
        if (textResultadoEst != null)
            textResultadoEst.text =
                "ESTACION 3 - Globo\n\n" +
                "El globo expulsa aire\nhacia ABAJO (accion).\n\n" +
                "El globo sube hacia\nARRIBA (reaccion).\n\n" +
                "Fuerzas iguales y opuestas.";
        StartCoroutine(OcultarDespues(panelResultadoEst, 20f));
    }

    public void MostrarObservacionGuiada(int hipotesis)
    {
        OcultarTodo(); CursorLibre(); SetGO(panelObservacion, true);
        string[] respTextos = {
            "El objeto mas pesado ejerce mayor fuerza.",
            "El objeto mas ligero ejerce mayor fuerza.",
            "Ambos ejercen la misma fuerza."
        };
        string tuRespuesta = hipotesis >= 0 && hipotesis < 3 ? respTextos[hipotesis] : "No respondiste.";
        if (textObservacion != null)
            textObservacion.text =
                "Tu respuesta fue:\n" + tuRespuesta + "\n\n" +
                "Lo que observaste:\n\n" +
                "Carro AZUL (1kg): mas rapido\n" +
                "Carro ROJO (3kg): mas lento\n\n" +
                "Las FUERZAS son iguales.\n" +
                "Las ACELERACIONES son distintas\nporque las masas son distintas.\n\n" +
                "a = F / m";
    }

    public void MostrarReflexion()
    {
        OcultarTodo(); CursorLibre(); SetGO(panelReflexion, true);
        if (textReflexion != null)
            textReflexion.text =
                "TERCERA LEY DE NEWTON\n\n" +
                "Si A ejerce una fuerza sobre B,\n" +
                "B ejerce una fuerza IGUAL sobre A.\n\n" +
                "Caracteristicas:\n" +
                "  Igual magnitud\n" +
                "  Direccion opuesta\n" +
                "  Actuan en cuerpos distintos\n" +
                "  Ocurren al mismo tiempo\n\n" +
                "Ejemplos que observaste:\n" +
                "  Resorte: empuja a ambos carros\n" +
                "  Astronautas: cada uno empuja al otro\n" +
                "  Globo: aire baja, globo sube\n\n" +
                "Las fuerzas son IGUALES.\n" +
                "Los efectos son DISTINTOS\n" +
                "segun la masa de cada cuerpo.\n\n" +
                "(F = m x a)";
    }

    public void MostrarEvaluacionPractica()
    {
        OcultarTodo(); CursorLibre(); SetGO(panelEvaluacion, true);
        if (textEvaluacion != null)
            textEvaluacion.text =
                "Desafio 1:\nLibera el resorte entre los\ncarros ROJO y AZUL.\n" +
                "Cual llega mas lejos y por que?\n\n" +
                "Desafio 2:\nHaz que los astronautas\nBLANCO y NARANJA se separen.\n" +
                "Quien empu jo a quien?\n\n" +
                "Desafio 3:\nActiva el globo.\n" +
                "Que provoca que suba?";
    }

    public void OcultarEvaluacionPractica() { SetGO(panelEvaluacion, false); }

    public void MostrarFeedbackEval(string msg, bool correcto)
    {
        if (textFeedbackEval == null) return;
        textFeedbackEval.text = msg;
        textFeedbackEval.color = correcto ? new Color(0.3f,1f,0.4f) : new Color(1f,0.5f,0.2f);
        StartCoroutine(LimpiarTexto(textFeedbackEval, 4f));
    }

    IEnumerator OcultarDespues(GameObject go, float t)
    { yield return new WaitForSeconds(t); SetGO(go, false); }

    IEnumerator LimpiarTexto(TextMeshProUGUI txt, float t)
    { yield return new WaitForSeconds(t); if (txt != null) txt.text = ""; }
}
