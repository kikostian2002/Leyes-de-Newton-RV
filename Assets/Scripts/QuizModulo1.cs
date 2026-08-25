using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizModulo1 : MonoBehaviour
{
    public static QuizModulo1 Instance { get; private set; }

    [HideInInspector] public TextMeshProUGUI textNumero;
    [HideInInspector] public TextMeshProUGUI textPregunta;
    [HideInInspector] public Button[] botonesOpciones;
    [HideInInspector] public TextMeshProUGUI[] textsOpciones;
    [HideInInspector] public TextMeshProUGUI textFeedback;
    [HideInInspector] public Button botonSiguiente;

    struct Pregunta { public string enunciado; public string[] opciones; public int correcta; }

    Pregunta[] preguntas = new Pregunta[]
    {
        new Pregunta{ enunciado="Que mantiene al objeto en movimiento sobre la superficie sin friccion?",
            opciones=new string[]{"Su propia inercia","Una fuerza constante que lo empuja","El motor del objeto","La gravedad"}, correcta=0 },
        new Pregunta{ enunciado="Que afirma la Primera Ley de Newton?",
            opciones=new string[]{"F = m x a","Todo cuerpo mantiene su estado de reposo o movimiento a menos que una fuerza neta actue sobre el","Accion y reaccion son iguales y opuestas","La energia no se crea ni se destruye"}, correcta=1 },
        new Pregunta{ enunciado="En la superficie rugosa el objeto se detiene porque...",
            opciones=new string[]{"Se queda sin energia solo","La friccion ejerce una fuerza neta que lo frena","El objeto pesa mucho","No hay razon fisica"}, correcta=1 },
    };

    int indiceActual = 0;
    int puntaje = 0;
    bool respondida = false;

    void Awake() { Instance = this; }

    public void IniciarQuiz()
    {
        indiceActual = 0;
        puntaje = 0;
        MostrarPregunta();
    }

    void MostrarPregunta()
    {
        respondida = false;
        var p = preguntas[indiceActual];
        if (textNumero != null) textNumero.text = "Pregunta " + (indiceActual + 1) + " / " + preguntas.Length;
        if (textPregunta != null) textPregunta.text = p.enunciado;
        if (textFeedback != null) textFeedback.text = "";
        if (botonSiguiente != null) botonSiguiente.gameObject.SetActive(false);

        for (int i = 0; i < botonesOpciones.Length; i++)
        {
            if (i < p.opciones.Length)
            {
                botonesOpciones[i].gameObject.SetActive(true);
                if (textsOpciones[i] != null) textsOpciones[i].text = p.opciones[i];
                var img = botonesOpciones[i].GetComponent<Image>();
                if (img != null) img.color = new Color(0.15f, 0.15f, 0.28f);
            }
            else
            {
                botonesOpciones[i].gameObject.SetActive(false);
            }
        }
    }

    public void Responder(int idx)
    {
        if (respondida) return;
        respondida = true;
        var p = preguntas[indiceActual];
        bool correcto = idx == p.correcta;
        if (correcto) puntaje++;

        for (int i = 0; i < p.opciones.Length; i++)
        {
            var img = botonesOpciones[i].GetComponent<Image>();
            if (img == null) continue;
            if (i == p.correcta) img.color = new Color(0.15f, 0.6f, 0.2f);
            else if (i == idx) img.color = new Color(0.6f, 0.15f, 0.15f);
        }

        if (textFeedback != null)
            textFeedback.text = correcto ? "Correcto!" : "Incorrecto. La respuesta era: " + p.opciones[p.correcta];

        if (botonSiguiente != null) botonSiguiente.gameObject.SetActive(true);
    }

    public void Siguiente()
    {
        indiceActual++;
        if (indiceActual >= preguntas.Length)
        {
            if (GM1.Instance != null) GM1.Instance.OnEvaluacionCompleta(puntaje, preguntas.Length);
            return;
        }
        MostrarPregunta();
    }
}
