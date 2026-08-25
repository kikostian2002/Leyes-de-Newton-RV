using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

// Convierte automaticamente cualquier Canvas en modo ScreenSpaceOverlay a
// WorldSpace cuando corremos en Android/VR, y lo deja "pegado" delante de
// la camara como un HUD. Ademas agranda textos y botones para que se lean
// bien con la mitad de resolucion por ojo que tiene el modo estereo -
// EXCEPTO en los canvases listados en canvasesYaAjustados, donde el tamano
// de fuente/contenedor ya fue calibrado a mano directamente en su builder.
// Tambien agrega un BoxCollider a cada boton para VRGazeSelector, y
// DESACTIVA el GraphicRaycaster del canvas (el sistema de clic por
// puntero/EventSystem queda desfasado en renderizado estereo, y competia
// con el sistema de gaze generando selecciones "al reves").
public class VRUIAdapter : MonoBehaviour
{
    [Header("Posicion del panel")]
    public float distancia = 2.0f;
    public float escala = 0.0012f;

    [Header("Legibilidad de texto/botones (canvases NO ajustados a mano)")]
    public float multiplicadorTexto = 1.15f;
    public float multiplicadorBotones = 1.1f;

    [Header("Canvases que ya tienen su tamano bien calibrado en el builder")]
    public string[] canvasesYaAjustados = new string[] { "Canvas_Menu" };

    [Tooltip("Cada cuanto revisa si aparecieron canvases nuevos (segundos)")]
    public float intervaloRevision = 0.4f;

    private readonly HashSet<Canvas> yaConvertidos = new HashSet<Canvas>();

    void Start()
    {
        if (!Application.isMobilePlatform) { enabled = false; return; }

        // Apagamos el EventSystem por completo en VR: el clic del control
        // Bluetooth solo debe procesarse a traves de VRGazeSelector (gaze +
        // boton), nunca a traves del puntero/EventSystem estandar, que
        // queda desfasado por el renderizado estereo y compite con el gaze.
        var es = FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>();
        if (es != null) es.enabled = false;

        StartCoroutine(RevisarCanvasesPeriodicamente());
    }

    IEnumerator RevisarCanvasesPeriodicamente()
    {
        var espera = new WaitForSeconds(intervaloRevision);
        while (true)
        {
            ConvertirCanvasesNuevos();
            yield return espera;
        }
    }

    bool EstaYaAjustado(string nombreCanvas)
    {
        foreach (var n in canvasesYaAjustados)
            if (n == nombreCanvas) return true;
        return false;
    }

    void ConvertirCanvasesNuevos()
    {
        if (Camera.main == null) return;

        Canvas[] canvases = FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (var canvas in canvases)
        {
            if (yaConvertidos.Contains(canvas)) continue;
            if (canvas.renderMode != RenderMode.ScreenSpaceOverlay) { yaConvertidos.Add(canvas); continue; }

            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;

            var rt = canvas.transform as RectTransform;
            if (rt != null)
            {
                rt.SetParent(Camera.main.transform, false);
                rt.localPosition = new Vector3(0f, 0f, distancia);
                rt.localRotation = Quaternion.identity;
                rt.localScale = Vector3.one * escala;
            }

            // Desactivamos el GraphicRaycaster (si existe) para que el
            // EventSystem no pueda "encontrar" botones via puntero - solo
            // el VRGazeSelector (fisica, no UI events) maneja los clics.
            var raycaster = canvas.GetComponent<UnityEngine.UI.GraphicRaycaster>();
            if (raycaster != null) raycaster.enabled = false;

            if (!EstaYaAjustado(canvas.gameObject.name))
                AgrandarTextoYBotones(canvas);

            AgregarCollidersABotones(canvas);

            yaConvertidos.Add(canvas);
        }
    }

    void AgrandarTextoYBotones(Canvas canvas)
    {
        var textosTMP = canvas.GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (var t in textosTMP)
            t.fontSize *= multiplicadorTexto;

        var textosLegacy = canvas.GetComponentsInChildren<UnityEngine.UI.Text>(true);
        foreach (var t in textosLegacy)
            t.fontSize = Mathf.RoundToInt(t.fontSize * multiplicadorTexto);

        var botones = canvas.GetComponentsInChildren<UnityEngine.UI.Button>(true);
        foreach (var b in botones)
        {
            var brt = b.GetComponent<RectTransform>();
            if (brt != null)
                brt.sizeDelta *= multiplicadorBotones;
        }
    }

    void AgregarCollidersABotones(Canvas canvas)
    {
        var botones = canvas.GetComponentsInChildren<UnityEngine.UI.Button>(true);
        foreach (var b in botones)
        {
            var rt = b.GetComponent<RectTransform>();
            if (rt == null) continue;

            var col = b.GetComponent<BoxCollider>();
            if (col == null) col = b.gameObject.AddComponent<BoxCollider>();

            col.isTrigger = false;
            col.center = Vector3.zero;
            col.size = new Vector3(rt.rect.width, rt.rect.height, 20f);
        }
    }
}
