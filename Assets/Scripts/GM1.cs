using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;
using System.Collections.Generic;

public class GM1 : MonoBehaviour
{
    public static GM1 Instance { get; private set; }

    public enum Fase { Bienvenida, Exploracion, Teoria, Desafios, Evaluacion, Completo }
    public Fase faseActual = Fase.Bienvenida;

    public UI1Manager uiManager;

    public Dictionary<string, (float distancia, float tiempo, float friccion)> resultados
        = new Dictionary<string, (float, float, float)>();
    HashSet<string> superficiesCompletadas = new HashSet<string>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (uiManager == null) uiManager = GetComponent<UI1Manager>();
        ConfigurarCalidad();
    }

    void ConfigurarCalidad()
    {
        bool movil = Application.isMobilePlatform;
        if (movil)
        {
            QualitySettings.antiAliasing = 2;
            QualitySettings.pixelLightCount = 1;
            QualitySettings.shadows = UnityEngine.ShadowQuality.HardOnly;
            QualitySettings.shadowResolution = UnityEngine.ShadowResolution.Low;
        }
        if (Camera.main != null)
        {
            var cd = Camera.main.GetUniversalAdditionalCameraData();
            if (cd != null && movil)
            {
                cd.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                cd.renderPostProcessing = false;
            }
        }
    }

    void Start() { StartCoroutine(IniciarConDelay()); }

    IEnumerator IniciarConDelay()
    {
        yield return new WaitForSeconds(0.4f);
        IniciarBienvenida();
    }

    public void IniciarBienvenida()
    {
        faseActual = Fase.Bienvenida;
        if (uiManager != null) uiManager.MostrarBienvenida();
    }

    public void OnEntendidoExplorar()
    {
        faseActual = Fase.Exploracion;
        if (uiManager != null) uiManager.MostrarExploracion();
    }

    public void RegistrarEmpuje(string superficie)
    {
        if (faseActual != Fase.Desafios) return;
        superficiesCompletadas.Add(superficie);
        if (uiManager != null) uiManager.ActualizarChecksDesafios(superficiesCompletadas);
    }

    public void ReportarExperimento(string superficie, float distancia, float tiempo, float friccion)
    {
        resultados[superficie] = (distancia, tiempo, friccion);
    }

    public void OnYaExplore()
    {
        IniciarTeoria();
    }

    public void IniciarTeoria()
    {
        faseActual = Fase.Teoria;
        // Limpia lo que haya quedado seleccionado de la Exploracion libre,
        // para que Desafios (que viene despues) arranque en blanco.
        var exp = FindAnyObjectByType<ExperimentoController1>();
        if (exp != null) exp.LimpiarSeleccion();
        if (uiManager != null) uiManager.MostrarTeoria();
    }

    public void IniciarDesafios()
    {
        faseActual = Fase.Desafios;
        superficiesCompletadas.Clear();
        if (uiManager != null) uiManager.MostrarDesafios(superficiesCompletadas);
    }

    public void IniciarEvaluacion()
    {
        faseActual = Fase.Evaluacion;
        if (uiManager != null) uiManager.MostrarEvaluacion();
        var quiz = FindAnyObjectByType<QuizModulo1>();
        if (quiz != null) quiz.IniciarQuiz();
    }

    public void OnEvaluacionCompleta(int puntaje, int total)
    {
        faseActual = Fase.Completo;
        bool aprobado = puntaje >= total;
        if (uiManager != null) uiManager.MostrarCompleto(puntaje, total, aprobado);
    }
}
