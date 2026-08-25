using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class QuizTeorico : MonoBehaviour
{
    [System.Serializable]
    public class Pregunta
    {
        public string enunciado;
        public string[] opciones;
        public int correcta;
    }

    public static QuizTeorico Instance { get; private set; }

    [HideInInspector] public GameObject panelQuiz;
    [HideInInspector] public TextMeshProUGUI textNumero;
    [HideInInspector] public TextMeshProUGUI textPregunta;
    [HideInInspector] public Button[] botonesOpciones = new Button[4];
    [HideInInspector] public TextMeshProUGUI[] textsOpciones = new TextMeshProUGUI[4];
    [HideInInspector] public GameObject panelFeedback;
    [HideInInspector] public TextMeshProUGUI textFeedback;
    [HideInInspector] public GameObject panelResultado;
    [HideInInspector] public TextMeshProUGUI textResultado;
    [HideInInspector] public Button botonSiguiente;
    [HideInInspector] public Button botonReintentar;

    private List<Pregunta> preguntas = new List<Pregunta>();
    private int indiceActual = 0;
    private int correctas = 0;
    private bool respondida = false;
    private CanvasGroup cg;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        CargarPreguntas();
    }

    void CargarPreguntas()
    {
        preguntas.Add(new Pregunta {
            enunciado = "Si aplicas la misma fuerza a 1 kg y a 5 kg, que ocurre?",
            opciones = new string[] { "El de 5 kg acelera mas", "El de 1 kg acelera mas", "Aceleran igual", "Ninguno se mueve" },
            correcta = 1
        });
        preguntas.Add(new Pregunta {
            enunciado = "Si duplicas la fuerza (misma masa), la aceleracion:",
            opciones = new string[] { "Se divide a la mitad", "Se mantiene igual", "Se duplica", "Se cuadruplica" },
            correcta = 2
        });
        preguntas.Add(new Pregunta {
            enunciado = "Un bloque de 4 kg recibe 20 N. Cual es su aceleracion?",
            opciones = new string[] { "80 m/s2", "16 m/s2", "5 m/s2", "0.2 m/s2" },
            correcta = 2
        });
        preguntas.Add(new Pregunta {
            enunciado = "Cual describe mejor la Segunda Ley de Newton?",
            opciones = new string[] { "Todo cuerpo en reposo permanece en reposo", "F = m x a", "A toda accion hay una reaccion", "La gravedad atrae los cuerpos" },
            correcta = 1
        });
        preguntas.Add(new Pregunta {
            enunciado = "Si la masa se triplica y la fuerza es igual, la aceleracion:",
            opciones = new string[] { "Se triplica", "Se duplica", "Se reduce a la tercera parte", "No cambia" },
            correcta = 2
        });
    }

    public void IniciarQuiz()
    {
        indiceActual = 0; correctas = 0; respondida = false;
        if (panelQuiz != null)
        {
            panelQuiz.SetActive(true);
            // Asegurar CanvasGroup en el panel al iniciar
            cg = panelQuiz.GetComponent<CanvasGroup>();
            if (cg == null) cg = panelQuiz.AddComponent<CanvasGroup>();
            cg.alpha = 1f;
        }
        if (panelResultado != null) panelResultado.SetActive(false);
        MostrarPregunta();
    }

    void MostrarPregunta()
    {
        respondida = false;
        var p = preguntas[indiceActual];
        if (textNumero != null) textNumero.text = "Pregunta " + (indiceActual + 1) + " / " + preguntas.Count;
        if (textPregunta != null) textPregunta.text = p.enunciado;
        if (panelFeedback != null) panelFeedback.SetActive(false);
        if (botonSiguiente != null) botonSiguiente.gameObject.SetActive(false);
        string[] letras = new string[] { "A", "B", "C", "D" };
        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            if (botonesOpciones[i] == null) continue;
            if (textsOpciones[i] != null) textsOpciones[i].text = letras[i] + ".  " + p.opciones[i];
            var img = botonesOpciones[i].GetComponent<Image>();
            if (img != null) img.color = new Color(0.15f, 0.15f, 0.28f);
            botonesOpciones[i].interactable = true;
        }
    }

    public void Responder(int indice)
    {
        if (respondida) return;
        respondida = true;
        var p = preguntas[indiceActual];
        bool ok = (indice == p.correcta);
        if (ok) correctas++;
        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            if (botonesOpciones[i] == null) continue;
            var img = botonesOpciones[i].GetComponent<Image>();
            if (img != null)
            {
                if (i == p.correcta) img.color = new Color(0.1f, 0.55f, 0.1f);
                else if (i == indice && !ok) img.color = new Color(0.55f, 0.1f, 0.1f);
            }
            botonesOpciones[i].interactable = false;
        }
        if (panelFeedback != null) panelFeedback.SetActive(true);
        if (textFeedback != null)
        {
            textFeedback.text = ok ? "Correcto!" : "Incorrecto. Era: " + p.opciones[p.correcta];
            textFeedback.color = ok ? new Color(0.3f, 1f, 0.4f) : new Color(1f, 0.4f, 0.3f);
        }
        if (botonSiguiente != null)
        {
            botonSiguiente.gameObject.SetActive(true);
            var bt = botonSiguiente.GetComponentInChildren<TextMeshProUGUI>();
            if (bt != null) bt.text = (indiceActual + 1 >= preguntas.Count) ? "Ver resultado" : "Siguiente  >";
        }
    }

    public void Siguiente()
    {
        indiceActual++;
        if (indiceActual >= preguntas.Count)
            MostrarResultado();
        else
            StartCoroutine(Transicion());
    }

    IEnumerator Transicion()
    {
        // Garantizar que CanvasGroup existe antes de animar
        if (cg == null)
        {
            if (panelQuiz != null)
                cg = panelQuiz.GetComponent<CanvasGroup>() ?? panelQuiz.AddComponent<CanvasGroup>();
        }

        if (cg != null)
        {
            float dur = 0.15f;
            for (float t = 0; t < dur; t += Time.deltaTime)
            {
                cg.alpha = 1f - (t / dur);
                yield return null;
            }
            cg.alpha = 0f;
            MostrarPregunta();
            for (float t = 0; t < dur; t += Time.deltaTime)
            {
                cg.alpha = t / dur;
                yield return null;
            }
            cg.alpha = 1f;
        }
        else
        {
            MostrarPregunta();
        }
    }

    void MostrarResultado()
    {
        if (panelQuiz != null) panelQuiz.SetActive(false);
        if (panelResultado != null) panelResultado.SetActive(true);
        bool aprobado = correctas >= 3;
        if (textResultado != null)
            textResultado.text =
                (aprobado ? "<color=#4DFF80><b>APROBADO</b></color>" : "<color=#FF5555><b>REPROBADO</b></color>") +
                "\n\nCorrectas: " + correctas + " / " + preguntas.Count +
                "\n\n" + (aprobado
                    ? "Excelente dominio de la Segunda Ley de Newton."
                    : "Repasa la teoria e intentalo de nuevo.");
        if (botonReintentar != null) botonReintentar.gameObject.SetActive(!aprobado);
    }

    public void Reintentar() { IniciarQuiz(); }

    public void Cerrar()
    {
        if (panelQuiz != null) panelQuiz.SetActive(false);
        if (panelResultado != null) panelResultado.SetActive(false);
    }
}
