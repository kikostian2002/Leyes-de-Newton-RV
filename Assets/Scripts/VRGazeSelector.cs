using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro;

public class VRGazeSelector : MonoBehaviour
{
    public float umbralStick = 0.5f;
    public float umbralMouseDelta = 8f;
    public float cooldownEntreSaltos = 0.35f;
    public float intervaloRevisionBotones = 0.3f;
    public float factorBrilloResaltado = 1.35f;
    public bool mostrarIndicador = true;

    [HideInInspector] public Vector3 puntoTeleportMundo;
    [HideInInspector] public bool hayPuntoTeleport = false;
    public float umbralAnguloTeleport = 35f;

    List<Button> botones = new List<Button>();
    int indice = 0;
    float cooldown = 0f;
    float proximaRevision = 0f;
    Image imagenResaltada;
    Color colorOriginal;
    TextMeshProUGUI indicadorText;
    bool miraTeleportAnterior = false;

    public void SetPuntoTeleport(Vector3 p) { puntoTeleportMundo = p; hayPuntoTeleport = true; }

    void Start()
    {
        bool vr = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;
        if (!vr || !mostrarIndicador) return;
        var canvasGO = new GameObject("Canvas_Indicador");
        var c = canvasGO.AddComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace; c.worldCamera = Camera.main;
        var rt = canvasGO.GetComponent<RectTransform>();
        rt.SetParent(transform, false);
        rt.sizeDelta = new Vector2(420, 60);
        rt.localPosition = new Vector3(0f, 0.55f, 1.0f);
        rt.localRotation = Quaternion.identity;
        rt.localScale = Vector3.one * 0.0008f;
        var bg = new GameObject("BG"); bg.transform.SetParent(canvasGO.transform, false);
        bg.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
        var bgrt = bg.GetComponent<RectTransform>();
        bgrt.anchorMin = Vector2.zero; bgrt.anchorMax = Vector2.one;
        bgrt.offsetMin = Vector2.zero; bgrt.offsetMax = Vector2.zero;
        var tGO = new GameObject("IndicadorText"); tGO.transform.SetParent(canvasGO.transform, false);
        indicadorText = tGO.AddComponent<TextMeshProUGUI>();
        indicadorText.fontSize = 30; indicadorText.color = Color.white;
        indicadorText.fontStyle = FontStyles.Bold; indicadorText.alignment = TextAlignmentOptions.Center;
        var trt = tGO.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(8, 3); trt.offsetMax = new Vector2(-8, -3);
    }

    bool MirandoTeleport()
    {
        if (!hayPuntoTeleport || Camera.main == null) return false;
        Vector3 dirAlLetrero = puntoTeleportMundo - Camera.main.transform.position;
        return Vector3.Angle(Camera.main.transform.forward, dirAlLetrero) < umbralAnguloTeleport;
    }

    bool EsObjetoInteractuable(Collider col)
    {
        if (col.GetComponent<BloqueController>() != null) return true;
        if (col.GetComponent<ObjetoModulo1>() != null) return true;
        return false;
    }

    void Update()
    {
        bool vr = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;
        if (!vr) return;

        bool miraTeleport = MirandoTeleport();
        bool cambioContexto = miraTeleport != miraTeleportAnterior;
        miraTeleportAnterior = miraTeleport;

        if (cambioContexto || Time.time >= proximaRevision)
        {
            RefrescarBotones(miraTeleport);
            proximaRevision = Time.time + intervaloRevisionBotones;
        }

        if (cooldown > 0f) cooldown -= Time.deltaTime;
        Vector2 dir = LeerDireccion();
        if (botones.Count > 0 && cooldown <= 0f && dir.sqrMagnitude > 0.01f) { MoverSeleccion(dir); cooldown = cooldownEntreSaltos; }
        if (botones.Count > 0) ResaltarActual();

        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit; bool hay = Physics.Raycast(ray, out hit, 15f);
        string nombreMirado = hay ? hit.collider.gameObject.name : "nada";
        bool miraBloque = hay && EsObjetoInteractuable(hit.collider);
        bool clic = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        if (botones.Count > 0 && clic && !miraBloque)
        {
            var b = botones[indice];
            if (b != null && b.interactable) b.onClick.Invoke();
        }
        if (indicadorText != null)
        {
            if (miraTeleport) indicadorText.text = "Menu de teleport";
            else if (miraBloque) indicadorText.text = nombreMirado;
            else if (botones.Count == 0 || indice >= botones.Count || botones[indice] == null) indicadorText.text = "";
            else
            {
                var txt = botones[indice].GetComponentInChildren<TextMeshProUGUI>();
                indicadorText.text = (txt != null && txt.text.Length > 0) ? txt.text : botones[indice].gameObject.name;
            }
        }
    }

    Vector2 LeerDireccion()
    {
        if (Gamepad.current != null) { var s = Gamepad.current.leftStick.ReadValue(); return s.magnitude < umbralStick ? Vector2.zero : s; }
        if (Mouse.current != null) { var d = Mouse.current.delta.ReadValue(); return d.magnitude < umbralMouseDelta ? Vector2.zero : d; }
        return Vector2.zero;
    }

    void MoverSeleccion(Vector2 dir)
    {
        Vector3 pos = botones[indice].transform.position;
        bool h = Mathf.Abs(dir.x) > Mathf.Abs(dir.y);
        int mejor = -1; float mejorD = float.MaxValue;
        for (int i = 0; i < botones.Count; i++)
        {
            if (i == indice) continue;
            Vector3 delta = botones[i].transform.position - pos;
            if (h) { if (dir.x > 0 && delta.x <= 0.0001f) continue; if (dir.x < 0 && delta.x >= -0.0001f) continue; }
            else { if (dir.y > 0 && delta.y <= 0.0001f) continue; if (dir.y < 0 && delta.y >= -0.0001f) continue; }
            float dist = delta.sqrMagnitude;
            if (dist < mejorD) { mejorD = dist; mejor = i; }
        }
        if (mejor >= 0) indice = mejor;
    }

    void RefrescarBotones(bool soloTeleport)
    {
        var todos = FindObjectsByType<Button>(FindObjectsSortMode.None);
        var nuevos = new List<Button>();
        foreach (var b in todos)
        {
            if (b == null || !b.gameObject.activeInHierarchy || !b.interactable) continue;
            if (b.gameObject.name.Contains("Debug") || b.gameObject.name.Contains("Indicador")) continue;
            bool esTeleport = b.gameObject.name.StartsWith("Btn_Teleport_");
            if (soloTeleport && !esTeleport) continue;
            if (!soloTeleport && esTeleport) continue;
            nuevos.Add(b);
        }
        Button antes = (botones.Count > 0 && indice < botones.Count) ? botones[indice] : null;
        bool cambio = nuevos.Count != botones.Count;
        if (!cambio) for (int i = 0; i < nuevos.Count; i++) if (nuevos[i] != botones[i]) { cambio = true; break; }
        if (cambio)
        {
            if (imagenResaltada != null) imagenResaltada.color = colorOriginal;
            imagenResaltada = null;
            botones = nuevos;
            int idx = antes != null ? botones.IndexOf(antes) : -1;
            indice = idx >= 0 ? idx : 0;
        }
    }

    void ResaltarActual()
    {
        if (indice < 0 || indice >= botones.Count) return;
        var img = botones[indice].GetComponent<Image>();
        if (img == imagenResaltada) return;
        if (imagenResaltada != null) imagenResaltada.color = colorOriginal;
        imagenResaltada = img;
        if (img != null)
        {
            colorOriginal = img.color;
            var c = colorOriginal;
            img.color = new Color(Mathf.Clamp01(c.r * factorBrilloResaltado), Mathf.Clamp01(c.g * factorBrilloResaltado), Mathf.Clamp01(c.b * factorBrilloResaltado), c.a);
        }
    }
}
