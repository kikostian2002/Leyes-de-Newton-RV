using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

[DefaultExecutionOrder(-100)]
public class Canvas3Builder : MonoBehaviour
{
    void Awake()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }
        if (GameObject.Find("Canvas3_UI") != null) { Destroy(this); return; }
        Build();
        Destroy(this);
    }

    void Build()
    {
        GameObject cvs = new GameObject("Canvas3_UI");
        Canvas c = cvs.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 10;
        CanvasScaler sc = cvs.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.matchWidthOrHeight = 0.5f;
        cvs.AddComponent<GraphicRaycaster>();

        var ui = FindAnyObjectByType<UI3Manager>();
        Canvas3BuilderPaneles.Build(cvs, ui);

        var q3 = FindAnyObjectByType<Quiz3Teorico>();
        if (q3 != null) Canvas3QuizBuilder.Build(cvs, q3);
    }

    public static TextMeshProUGUI Mk(GameObject p,string n,string t,int fs,Vector2 pos,Vector2 sz)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p.transform,false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = t; tmp.fontSize = fs; tmp.color = Color.white; tmp.enableWordWrapping = true;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.pivot = new Vector2(0.5f,0.5f); rt.anchoredPosition = pos; rt.sizeDelta = sz;
        return tmp;
    }

    public static GameObject Pnl(GameObject p,string n,Vector2 aMin,Vector2 aMax,Vector2 pos,Vector2 sz,Color col)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p.transform,false);
        go.AddComponent<Image>().color = col;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = sz;
        return go;
    }

    public static Button Btn(GameObject p,string n,string txt,Vector2 pos,Vector2 sz,Color col)
    {
        GameObject go = new GameObject(n);
        go.transform.SetParent(p.transform,false);
        go.AddComponent<Image>().color = col;
        var btn = go.AddComponent<Button>();
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.pivot = new Vector2(0.5f,0.5f); rt.anchoredPosition = pos; rt.sizeDelta = sz;
        var tgo = new GameObject("Txt"); tgo.transform.SetParent(go.transform,false);
        var tmp = tgo.AddComponent<TextMeshProUGUI>();
        // Subido de 17 fijo a algo proporcional al alto del boton (piso 24),
        // igual que ya hicimos en UIFactory para 2da_Ley.
        tmp.text = txt; tmp.fontSize = Mathf.Max(24f, sz.y * 0.42f); tmp.color = Color.white;
        tmp.fontStyle = FontStyles.Bold; tmp.alignment = TextAlignmentOptions.Center;
        var trt = tgo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
        return btn;
    }
}
