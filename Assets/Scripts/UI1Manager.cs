using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class UI1Manager : MonoBehaviour
{
    [HideInInspector] public GameObject hudPanel;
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

    void SetGO(GameObject go, bool v) { if (go != null) go.SetActive(v); }

    void OcultarTodo()
    {
        SetGO(panelBienvenida, false); SetGO(panelInstruccion, false);
        SetGO(panelTeoria, false); SetGO(panelDesafios, false);
        SetGO(panelEvaluacion, false); SetGO(panelCompleto, false);
        if (botonYaExplore != null) botonYaExplore.gameObject.SetActive(false);
    }

    public void MostrarBienvenida()
    {
        OcultarTodo();
        SetGO(hudPanel, false); // no hace falta mientras no hay nada que empujar todavia
        SetGO(panelBienvenida, true);
    }

    public void MostrarExploracion()
    {
        SetGO(panelBienvenida, false);
        SetGO(panelInstruccion, true);
        SetGO(hudPanel, true); // ahora si, vas a empujar objetos
        if (botonYaExplore != null) botonYaExplore.gameObject.SetActive(true);
        if (textInstruccion != null)
            textInstruccion.text = "Mira un objeto y hace clic para seleccionarlo.\nClic de nuevo para cargar fuerza, y otra vez para empujarlo.";
    }

    public void MostrarTeoria()
    {
        OcultarTodo();
        SetGO(hudPanel, false); // pantalla informativa, no interactuas con objetos
        SetGO(panelTeoria, true);
    }

    public void MostrarDesafios(HashSet<string> superficiesCompletadas)
    {
        OcultarTodo();
        SetGO(hudPanel, true); // aca si volves a empujar objetos
        SetGO(panelDesafios, true);
        ActualizarChecksDesafios(superficiesCompletadas);
    }

    public void ActualizarChecksDesafios(HashSet<string> superficiesCompletadas)
    {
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
        OcultarTodo();
        SetGO(hudPanel, false);
        SetGO(panelEvaluacion, true);
    }

    public void MostrarCompleto(int puntaje, int total, bool aprobado)
    {
        OcultarTodo();
        SetGO(hudPanel, false);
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
