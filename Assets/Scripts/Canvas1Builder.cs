using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public static partial class Canvas1Builder
{
    public static void Init(GameObject anchor)
    {
        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }
        if (GameObject.Find("Canvas1_UI") != null) return;
        Build();
    }

    static void Build()
    {
        var cvs = new GameObject("Canvas1_UI");
        var c = cvs.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 10;
        var sc = cvs.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
        cvs.AddComponent<GraphicRaycaster>();

        var ui = Object.FindAnyObjectByType<UI1Manager>();
        var exp = Object.FindAnyObjectByType<ExperimentoController1>();

        BuildHUD(cvs, exp, ui);
        BuildBarraFuerza(cvs, exp, ui);
        BuildBotonMenu(cvs);
        BuildBienvenida(cvs, ui);
        BuildInstruccion(cvs, ui);
        BuildTeoria(cvs, ui);
        BuildObsReflEvalCompleto(cvs, ui);
        BuildEvaluacionYCompleto(cvs, ui);
    }

    static void BuildHUD(GameObject cvs, ExperimentoController1 exp, UI1Manager ui)
    {
        var hud = Pnl(cvs,"HUD_Panel",new Vector2(0,1),new Vector2(0,1),new Vector2(240,-185),new Vector2(460,340),new Color(0.05f,0.05f,0.1f,0.9f));
        var tit = Mk(hud,"HUD_Title","OBJETO SELECCIONADO",28,new Vector2(0,138),new Vector2(440,36));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.4f,0.9f,1f); tit.alignment = TextAlignmentOptions.Center;
        var sup = Mk(hud,"Text_Superficie","Superficie: -",28,new Vector2(0,78),new Vector2(440,36));
        sup.fontStyle = FontStyles.Bold;
        var dist = Mk(hud,"Text_Distancia","Distancia: 0.0 m",28,new Vector2(0,22),new Vector2(440,36));
        dist.fontStyle = FontStyles.Bold; dist.color = new Color(0.5f,1f,0.6f);
        var vel = Mk(hud,"Text_Velocidad","Velocidad: 0.0 m/s",28,new Vector2(0,-34),new Vector2(440,36));
        vel.fontStyle = FontStyles.Bold; vel.color = new Color(1f,0.8f,0.4f);
        var velMax = Mk(hud,"Text_VelocidadMax","Vel. maxima: 0.0 m/s",28,new Vector2(0,-90),new Vector2(440,36));
        velMax.fontStyle = FontStyles.Bold; velMax.color = new Color(1f,0.5f,0.5f);
        if (exp != null) { exp.textSuperficie = sup; exp.textDistancia = dist; exp.textVelocidad = vel; exp.textVelocidadMax = velMax; }
        if (ui != null) ui.hudPanel = hud;
        // Arranca oculto - MostrarExploracion/MostrarDesafios lo vuelven a
        // mostrar cuando de verdad hace falta.
        hud.SetActive(false);
    }

    public static TextMeshProUGUI Mk(GameObject p,string n,string t,int fs,Vector2 pos,Vector2 sz)
    {
        var go = new GameObject(n); go.transform.SetParent(p.transform,false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = t; tmp.fontSize = fs; tmp.color = Color.white; tmp.enableWordWrapping = true;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.pivot = new Vector2(0.5f,0.5f); rt.anchoredPosition = pos; rt.sizeDelta = sz;
        return tmp;
    }

    public static GameObject Pnl(GameObject p,string n,Vector2 aMin,Vector2 aMax,Vector2 pos,Vector2 sz,Color col)
    {
        var go = new GameObject(n); go.transform.SetParent(p.transform,false);
        go.AddComponent<Image>().color = col;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = sz;
        return go;
    }

    public static Button Btn(GameObject p,string n,string txt,Vector2 pos,Vector2 sz,Color col)
    {
        var go = new GameObject(n); go.transform.SetParent(p.transform,false);
        go.AddComponent<Image>().color = col;
        var btn = go.AddComponent<Button>();
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.pivot = new Vector2(0.5f,0.5f); rt.anchoredPosition = pos; rt.sizeDelta = sz;
        var tgo = new GameObject("Txt"); tgo.transform.SetParent(go.transform,false);
        var tmp = tgo.AddComponent<TextMeshProUGUI>();
        tmp.text = txt; tmp.fontSize = Mathf.Max(28f, sz.y*0.45f); tmp.color = Color.white;
        tmp.fontStyle = FontStyles.Bold; tmp.alignment = TextAlignmentOptions.Center;
        var trt = tgo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero; trt.offsetMax = Vector2.zero;
        return btn;
    }

    public static Slider Sld(GameObject p,string n,Vector2 pos,Vector2 sz)
    {
        var go = new GameObject(n); go.transform.SetParent(p.transform,false);
        var sld = go.AddComponent<Slider>();
        sld.minValue = 0; sld.maxValue = 1; sld.value = 0;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = sz;
        var bg = new GameObject("Background"); bg.transform.SetParent(go.transform,false);
        bg.AddComponent<Image>().color = new Color(0.2f,0.2f,0.2f);
        var bgrt = bg.GetComponent<RectTransform>();
        bgrt.anchorMin = Vector2.zero; bgrt.anchorMax = Vector2.one;
        bgrt.offsetMin = Vector2.zero; bgrt.offsetMax = Vector2.zero;
        var fill = new GameObject("Fill"); fill.transform.SetParent(go.transform,false);
        fill.AddComponent<Image>().color = new Color(1f,0.4f,0f);
        var frt = fill.GetComponent<RectTransform>();
        frt.anchorMin = Vector2.zero; frt.anchorMax = new Vector2(0,1);
        frt.offsetMin = Vector2.zero; frt.offsetMax = Vector2.zero;
        sld.fillRect = frt;
        return sld;
    }
}
