using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VRTeleport : MonoBehaviour
{
    public string[] nombres = { "Entrada", "Carritos", "Astronautas", "Globo" };
    public Vector3[] posiciones = {
        new Vector3(0f, 1.6f, 2f),
        new Vector3(-10f, 1.6f, -6f),
        new Vector3(0f, 1.6f, -6f),
        new Vector3(10f, 1.6f, -6f)
    };
    public Vector3 offsetLetrero = new Vector3(1.4f, 0f, 0.6f);

    GameObject canvasActual;
    int indiceActual = 0;

    void Start()
    {
        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;
        if (!vrActivo) return;
        ConstruirLetreroPara(0);
    }

    public void MoverA(int idx)
    {
        Camera.main.transform.position = posiciones[idx];
        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;
        if (vrActivo) ConstruirLetreroPara(idx);
    }

    void ConstruirLetreroPara(int idx)
    {
        indiceActual = idx;
        if (canvasActual != null) Destroy(canvasActual);

        Vector3 posJugador = posiciones[idx];
        Vector3 posLetrero = posJugador + offsetLetrero;
        Quaternion rot = Quaternion.LookRotation(posLetrero - posJugador);

        canvasActual = new GameObject("Canvas_Teleport");
        Canvas c = canvasActual.AddComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace;
        c.worldCamera = Camera.main;
        RectTransform rt = canvasActual.GetComponent<RectTransform>();
        rt.position = posLetrero;
        rt.rotation = rot;
        rt.sizeDelta = new Vector2(260, 260);
        rt.localScale = Vector3.one * 0.0022f;

        GameObject bg = new GameObject("BG");
        bg.transform.SetParent(canvasActual.transform, false);
        bg.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);
        RectTransform bgrt = bg.GetComponent<RectTransform>();
        bgrt.anchorMin = Vector2.zero; bgrt.anchorMax = Vector2.one;
        bgrt.offsetMin = Vector2.zero; bgrt.offsetMax = Vector2.zero;

        GameObject titGO = new GameObject("Titulo");
        titGO.transform.SetParent(canvasActual.transform, false);
        var tit = titGO.AddComponent<TextMeshProUGUI>();
        tit.text = "IR A:";
        tit.fontSize = 24; tit.color = new Color(0.7f, 0.85f, 1f);
        tit.fontStyle = FontStyles.Bold; tit.alignment = TextAlignmentOptions.Center;
        RectTransform titrt = titGO.GetComponent<RectTransform>();
        titrt.anchorMin = new Vector2(0.5f, 1f); titrt.anchorMax = new Vector2(0.5f, 1f);
        titrt.pivot = new Vector2(0.5f, 1f);
        titrt.anchoredPosition = new Vector2(0, -10);
        titrt.sizeDelta = new Vector2(240, 36);

        float y = -54f;
        for (int i = 0; i < nombres.Length; i++)
        {
            if (i == idx) continue;
            int destino = i;
            GameObject btnGO = new GameObject("Btn_Teleport_" + nombres[i]);
            btnGO.transform.SetParent(canvasActual.transform, false);
            btnGO.AddComponent<Image>().color = new Color(0.15f, 0.2f, 0.35f);
            var btn = btnGO.AddComponent<Button>();
            var colors = btn.colors;
            colors.highlightedColor = new Color(0.25f, 0.35f, 0.55f);
            btn.colors = colors;
            RectTransform brt = btnGO.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f, 1f); brt.anchorMax = new Vector2(0.5f, 1f);
            brt.pivot = new Vector2(0.5f, 1f);
            brt.anchoredPosition = new Vector2(0, y);
            brt.sizeDelta = new Vector2(230, 58);

            GameObject txtGO = new GameObject("Txt");
            txtGO.transform.SetParent(btnGO.transform, false);
            var txt = txtGO.AddComponent<TextMeshProUGUI>();
            txt.text = nombres[i];
            txt.fontSize = 26; txt.color = Color.white;
            txt.fontStyle = FontStyles.Bold; txt.alignment = TextAlignmentOptions.Center;
            RectTransform trt = txtGO.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;

            btn.onClick.AddListener(() => { MoverA(destino); });
            y -= 68f;
        }

        var selector = Camera.main.GetComponent<VRGazeSelector>();
        if (selector != null) selector.SetPuntoTeleport(posLetrero);
    }
}
