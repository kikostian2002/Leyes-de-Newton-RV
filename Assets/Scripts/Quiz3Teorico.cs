using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class Quiz3Teorico : MonoBehaviour
{
    public static Quiz3Teorico Instance { get; private set; }

    public class Pregunta
    {
        public string enunciado;
        public string[] opciones;
        public int correcta;
    }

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
    private int indice = 0;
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
            enunciado = "Si la Tierra atrae una manzana con 1 N, con que fuerza la manzana atrae a la Tierra?",
            opciones = new string[] { "0 N", "0.5 N", "1 N", "Depende de la masa" },
            correcta = 2
        });
        preguntas.Add(new Pregunta {
            enunciado = "Un cohete expulsa gases hacia abajo. Que ocurre con el cohete?",
            opciones = new string[] { "Es empujado hacia abajo", "Permanece quieto", "Recibe una fuerza hacia arriba", "No existe reaccion" },
            correcta = 2
        });
        preguntas.Add(new Pregunta {
            enunciado = "Un patinador de 50 kg empuja una pared con 80 N. Con que fuerza lo empuja la pared?",
            opciones = new string[] { "40 N", "80 N", "130 N", "Depende del peso" },
            correcta = 1
        });
        preguntas.Add(new Pregunta {
            enunciado = "Dos carritos se separan con resorte (1kg y 3kg). Las fuerzas sobre cada uno son:",
            opciones = new string[] { "El de 1kg recibe mas fuerza", "El de 3kg recibe mas fuerza", "Ambos reciben la misma fuerza", "No hay reaccion" },
            correcta = 2
        });
        preguntas.Add(new Pregunta {
            enunciado = "Las fuerzas de accion y reaccion actuan sobre:",
            opciones = new string[] { "El mismo cuerpo", "Cuerpos distintos", "Solo el cuerpo mas pesado", "El que inicio el movimiento" },
            correcta = 1
        });
    }

    public void IniciarQuiz()
    {
        StartCoroutine(IniciarConDelay());
    }

    IEnumerator IniciarConDelay()
    {
        // Esperar referencias UI
        float t = 0f;
        while (textPregunta == null && t < 3f)
        {
            yield return new WaitForSeconds(0.05f);
            t += 0.05f;
        }

        indice = 0; correctas = 0; respondida = false;

        if (panelQuiz != null)
        {
            panelQuiz.SetActive(true);
            // Agregar CanvasGroup aqui, cuando el panel ya existe y esta activo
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
        var p = preguntas[indice];
        if (textNumero != null) textNumero.text = "Pregunta " + (indice + 1) + " / " + preguntas.Count;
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

    public void Responder(int idx)
    {
        if (respondida) return;
        respondida = true;
        var p = preguntas[indice];
        bool ok = (idx == p.correcta);
        if (ok) correctas++;
        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            if (botonesOpciones[i] == null) continue;
            var img = botonesOpciones[i].GetComponent<Image>();
            if (img != null)
            {
                if (i == p.correcta) img.color = new Color(0.1f, 0.55f, 0.1f);
                else if (i == idx && !ok) img.color = new Color(0.55f, 0.1f, 0.1f);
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
            if (bt != null) bt.text = (indice + 1 >= preguntas.Count) ? "Ver resultado" : "Siguiente >";
        }
    }

    public void Siguiente()
    {
        indice++;
        if (indice >= preguntas.Count) MostrarResultado();
        else StartCoroutine(Transicion());
    }

    IEnumerator Transicion()
    {
        // Obtener o crear CanvasGroup de forma segura
        if (cg == null && panelQuiz != null)
        {
            cg = panelQuiz.GetComponent<CanvasGroup>();
            if (cg == null) cg = panelQuiz.AddComponent<CanvasGroup>();
        }
        if (cg != null)
        {
            for (float t = 0; t < 0.15f; t += Time.deltaTime) { cg.alpha = 1f - t/0.15f; yield return null; }
            cg.alpha = 0f;
            MostrarPregunta();
            for (float t = 0; t < 0.15f; t += Time.deltaTime) { cg.alpha = t/0.15f; yield return null; }
            cg.alpha = 1f;
        }
        else MostrarPregunta();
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
                    ? "Excelente dominio de la Tercera Ley de Newton."
                    : "Repasa la teoria e intentalo de nuevo.");
        if (botonReintentar != null) botonReintentar.gameObject.SetActive(!aprobado);
    }

    public void Reintentar() { StartCoroutine(IniciarConDelay()); }
    public void Cerrar()
    {
        if (panelQuiz != null) panelQuiz.SetActive(false);
        if (panelResultado != null) panelResultado.SetActive(false);
    }
}
