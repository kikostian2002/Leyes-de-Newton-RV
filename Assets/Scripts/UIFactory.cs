using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class UIFactory
{
    public static GameObject Pnl(GameObject parent, string nombre,
        Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<Image>().color = color;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = anchoredPos; rt.sizeDelta = size;
        return go;
    }

    public static TextMeshProUGUI Txt(GameObject parent, string nombre, string texto,
        int fontSize, Vector2 pos,
        FontStyle style = FontStyle.Normal,
        Color? color = null, TextAnchor anchor = TextAnchor.UpperLeft)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(parent.transform, false);
        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.fontSize = fontSize;
        tmp.color = color ?? Color.white;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;
        if (style == FontStyle.Bold) tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = AnchorToTMP(anchor);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        // Antes: tamaño fijo de 200x30 sin importar el fontSize (causaba wrap
        // forzado a lineas muy angostas y texto amontonado). Ahora la caja
        // escala con el tamaño de fuente pedido, dejando lugar para ~2 lineas
        // de texto legible sin forzar un wrap innecesario.
        float ancho = Mathf.Max(200f, fontSize * 11f);
        float alto = Mathf.Max(30f, fontSize * 1.6f);
        rt.sizeDelta = new Vector2(ancho, alto);
        return tmp;
    }

    static TextAlignmentOptions AnchorToTMP(TextAnchor a)
    {
        switch (a)
        {
            case TextAnchor.MiddleCenter: return TextAlignmentOptions.Center;
            case TextAnchor.UpperCenter:  return TextAlignmentOptions.Top;
            case TextAnchor.UpperLeft:    return TextAlignmentOptions.TopLeft;
            case TextAnchor.MiddleLeft:   return TextAlignmentOptions.Left;
            default: return TextAlignmentOptions.TopLeft;
        }
    }

    public static Button Btn(GameObject parent, string nombre, string texto,
        Vector2 pos, Vector2 size, Color color)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<Image>().color = color;
        Button btn = go.AddComponent<Button>();
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size;

        GameObject txtGO = new GameObject(nombre + "_Txt");
        txtGO.transform.SetParent(go.transform, false);
        TextMeshProUGUI tmp = txtGO.AddComponent<TextMeshProUGUI>();
        tmp.text = texto;
        // Antes: 18 fijo sin importar el tamaño del boton. Ahora escala un poco
        // con el tamaño del boton (mas legible en botones grandes) con un piso de 22.
        tmp.fontSize = Mathf.Max(22f, size.y * 0.45f);
        tmp.color = Color.white; tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        RectTransform trt = txtGO.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
        return btn;
    }

    public static Slider Sld(GameObject parent, string nombre, Vector2 pos, Vector2 size)
    {
        GameObject go = new GameObject(nombre);
        go.transform.SetParent(parent.transform, false);
        Slider sld = go.AddComponent<Slider>();
        sld.minValue = 0; sld.maxValue = 1; sld.value = 0;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = size;

        GameObject bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        bg.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);
        RectTransform bgRT = bg.GetComponent<RectTransform>();
        bgRT.anchorMin = Vector2.zero; bgRT.anchorMax = Vector2.one;
        bgRT.offsetMin = Vector2.zero; bgRT.offsetMax = Vector2.zero;

        GameObject fill = new GameObject("Fill");
        fill.transform.SetParent(go.transform, false);
        fill.AddComponent<Image>().color = new Color(1f, 0.4f, 0f);
        RectTransform fillRT = fill.GetComponent<RectTransform>();
        fillRT.anchorMin = Vector2.zero; fillRT.anchorMax = new Vector2(0, 1);
        fillRT.offsetMin = Vector2.zero; fillRT.offsetMax = Vector2.zero;
        sld.fillRect = fillRT;
        return sld;
    }

    public static T Deep<T>(GameObject root, string nombre) where T : Component
    {
        Transform f = FindDeep(root.transform, nombre);
        return f != null ? f.GetComponent<T>() : null;
    }

    public static GameObject DeepGO(GameObject root, string nombre)
    {
        Transform f = FindDeep(root.transform, nombre);
        return f != null ? f.gameObject : null;
    }

    static Transform FindDeep(Transform parent, string nombre)
    {
        if (parent.name == nombre) return parent;
        foreach (Transform child in parent)
        {
            Transform r = FindDeep(child, nombre);
            if (r != null) return r;
        }
        return null;
    }
}
