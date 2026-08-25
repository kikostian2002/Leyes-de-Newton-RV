using UnityEngine;

public class EvaluacionController : MonoBehaviour
{
    public ExperimentoController experimentoController;
    public UIManager uiManager;

    private bool d1 = false;
    private bool d2 = false;
    private bool d3 = false;
    private int experimentos = 0;
    private float fuerzaRef = -1f;

    void Start()
    {
        // Nos aseguramos de usar la MISMA instancia de UIManager que
        // CanvasBuilder conecto con los checks (en vez de confiar en una
        // referencia vieja arrastrada a mano en el Inspector).
        if (uiManager == null) uiManager = FindAnyObjectByType<UIManager>();
    }

    void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.faseActual != GameManager.Fase.Quiz) return;
        if (uiManager == null) uiManager = FindAnyObjectByType<UIManager>();

        var bloques = FindObjectsByType<BloqueController>(FindObjectsInactive.Exclude);
        foreach (var b in bloques)
        {
            if (!b.estaSeleccionado) continue;
            float acel = Mathf.Abs(b.Aceleracion);
            float dist = b.DistanciaRecorrida;

            if (!d1 && b.masa == 1f && acel > 30f)
            {
                d1 = true;
                if (uiManager != null)
                {
                    uiManager.MostrarFeedbackQuiz("Desafio 1 completado! Aceleracion: " + acel.ToString("F1") + " m/s2");
                    uiManager.ActualizarChecksDesafios(d1, d2, d3);
                }
            }
            if (!d2 && b.masa == 5f && acel > 0.1f && acel < 3f)
            {
                d2 = true;
                if (uiManager != null)
                {
                    uiManager.MostrarFeedbackQuiz("Desafio 2 completado! Aceleracion baja: " + acel.ToString("F1") + " m/s2");
                    uiManager.ActualizarChecksDesafios(d1, d2, d3);
                }
            }
        }
        if (d1 && d2 && d3 && uiManager != null)
            uiManager.MostrarFeedbackQuiz("Todos los desafios completados!");
    }

    public void RegistrarExperimento(float fuerza)
    {
        if (GameManager.Instance == null || GameManager.Instance.faseActual != GameManager.Fase.Quiz) return;
        if (uiManager == null) uiManager = FindAnyObjectByType<UIManager>();
        if (fuerzaRef < 0f) fuerzaRef = fuerza;
        if (Mathf.Abs(fuerza - fuerzaRef) < 3f)
        {
            experimentos++;
            if (experimentos >= 3 && !d3)
            {
                d3 = true;
                if (uiManager != null)
                {
                    uiManager.MostrarFeedbackQuiz("Desafio 3 completado! Comparaste los 3 bloques.");
                    uiManager.ActualizarChecksDesafios(d1, d2, d3);
                }
            }
        }
        else { fuerzaRef = fuerza; experimentos = 1; }
    }
}
