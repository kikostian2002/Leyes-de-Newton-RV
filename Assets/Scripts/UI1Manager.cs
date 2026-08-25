using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class UI1Manager : MonoBehaviour
{
    [HideInInspector] public GameObject panelBienvenida;
    [HideInInspector] public Button botonEntendido;
    [HideInInspector] public GameObject panelInstruccion;
    [HideInInspector] public TextMeshProUGUI textInstruccion;
    [HideInInspector] public Button botonYaExplore;
    [HideInInspector] public GameObject panelTeoria;
    [HideInInspector] public GameObject panelDesafios;
    [HideInInspector] public TextMeshProUGUI[] checksDesafiosResumen;
    [HideInInspector] public GameObject panelEvaluacion;
    [HideInInspector] public GameObject panelCompleto;
    [HideInInspector] public TextMeshProUGUI textCompleto;

    static readonly string[] ORDEN_SUPERFICIES = { "Rugosa", "Lisa", "Sin friccion" };
    HashSet<string> ultimoEstado = new HashSet<string>();

    void SetGO(GameObject go, bool v) { if (go != null) go.SetActive(v); }
    void CursorLibre() { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }

    void OcultarTodo()
    {
        SetGO(panelBienvenida, false); SetGO(panelInstruccion, false);
        SetGO(panelTeoria, false); SetGO(panelDesafios, false);
        SetGO(panelEvaluacion, false); SetGO(panelCompleto, false);
        if (botonYaExplore != null) botonYaExplore.gameObject.SetActive(false);
    }

    public void MostrarBienvenida()
    {
        OcultarTodo(); CursorLibre();
        SetGO(panelBienvenida, true);
    }

    // Exploracion libre, SIN panel de retos todavia (eso aparece recien en
    // la fase de Desafios).
    public void MostrarExploracion()
    {
        SetGO(panelBienvenida, false);
        SetGO(panelInstruccion, true);
        if (botonYaExplore != null) botonYaExplore.gameObject.SetActive(true);
        if (textInstruccion != null)
            textInstruccion.text = "Mira un objeto y hace clic para seleccionarlo.\nClic de nuevo para cargar fuerza, y otra vez para empujarlo.";
    }

    public void MostrarTeoria()
    {
        OcultarTodo(); CursorLibre();
        SetGO(panelTeoria, true);
    }

    // Fase de Desafios: panel al costado, no bloquea la interaccion con los
    // objetos. Los checks se actualizan en vivo via ActualizarChecksDesafios,
    // llamado desde GM1 cada vez que se empuja algo (sin importar la fase).
    public void MostrarDesafios(HashSet<string> superficiesCompletadas)
    {
        OcultarTodo(); CursorLibre();
        SetGO(panelDesafios, true);
        ActualizarChecksDesafios(superficiesCompletadas);
    }

    public void ActualizarChecksDesafios(HashSet<string> superficiesCompletadas)
    {
        ultimoEstado = superficiesCompletadas;
        if (checksDesafiosResumen == null) return;
        for (int i = 0; i < ORDEN_SUPERFICIES.Length && i < checksDesafiosResumen.Length; i++)
        {
            if (checksDesafiosResumen[i] == null) continue;
            bool hecho = superficiesCompletadas.Contains(ORDEN_SUPERFICIES[i]);
            checksDesafiosResumen[i].text = hecho ? "Completado" : "Pendiente";
            checksDesafiosResumen[i].color = hecho ? new Color(0.3f, 1f, 0.4f) : new Color(1f, 0.6f, 0.3f);
        }
    }

    public void MostrarEvaluacion()
    {
        OcultarTodo(); CursorLibre();
        SetGO(panelEvaluacion, true);
    }

    public void MostrarCompleto(int puntaje, int total, bool aprobado)
    {
        OcultarTodo(); CursorLibre();
        SetGO(panelCompleto, true);
        if (textCompleto != null)
        {
            string msg = aprobado ? "APROBADO!" : "NO APROBADO - intenta de nuevo";
            Color c = aprobado ? new Color(0.3f, 1f, 0.4f) : new Color(1f, 0.4f, 0.3f);
            textCompleto.text = "Obtuviste " + puntaje + " de " + total + " correctas\n\n" + msg;
            textCompleto.color = c;
        }
    }
}
