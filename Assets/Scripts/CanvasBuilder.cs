using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public partial class CanvasBuilder : MonoBehaviour
{
    void Awake()
    {
        CrearEventSystem();
        if (GameObject.Find("Canvas_UI") != null) { Destroy(this); return; }
        BuildCanvas();
        Destroy(this);
    }

    void CrearEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();
    }

    void BuildCanvas()
    {
        var cvs = new GameObject("Canvas_UI");
        var c = cvs.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 10;
        var sc = cvs.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
        cvs.AddComponent<GraphicRaycaster>();
        BuildHUD(cvs); BuildBarraInferior(cvs); BuildBotonMenu(cvs);
        BuildPanelBienvenida(cvs); BuildPanelObservacion(cvs);
        CanvasBuilderTeoria.Build(cvs); BuildPanelQuiz(cvs);
        var qt = FindAnyObjectByType<QuizTeorico>();
        if (qt != null) QuizTeoricoBuilder.Build(cvs, qt);
    }

    void BuildBotonMenu(GameObject cvs)
    {
        var btn = BtnSimple(cvs,"Boton_MenuPrincipal","Menu principal",new Vector2(0,-40),new Vector2(260,58),new Color(0.3f,0.2f,0.1f));
        var rt = btn.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,1f); rt.anchorMax = new Vector2(0.5f,1f); rt.pivot = new Vector2(0.5f,1f);
        btn.GetComponent<Button>().onClick.AddListener(() => { SceneManager.LoadScene("MenuPrincipal"); });
    }

    public static TextMeshProUGUI MkTxt(GameObject p, string n, string t, int fs, Vector2 pos, Vector2 size)
    {
        var tmp = UIFactory.Txt(p, n, t, fs, pos);
        tmp.rectTransform.sizeDelta = size;
        return tmp;
    }

    public static GameObject BtnSimple(GameObject parent, string nombre, string texto, Vector2 pos, Vector2 size, Color color)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(parent.transform, false);
        go.AddComponent<Image>().color = color;
        go.AddComponent<Button>();
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.pivot = new Vector2(0.5f,0.5f); rt.anchoredPosition = pos; rt.sizeDelta = size;
        var txt = MkTxt(go, nombre+"_Txt", texto, 33, Vector2.zero, size-new Vector2(4,4));
        txt.fontStyle = FontStyles.Bold; txt.color = Color.white; txt.alignment = TextAlignmentOptions.Center;
        return go;
    }

    void BuildHUD(GameObject cvs)
    {
        // Agrandado (era 420x300, letra 32) para que se lea mejor.
        var hud = UIFactory.Pnl(cvs,"HUD_Panel",new Vector2(0,1),new Vector2(0,1),new Vector2(230,-170),new Vector2(460,340),new Color(0.05f,0.05f,0.1f,0.9f));
        var tit = MkTxt(hud,"HUD_Title","LABORATORIO",38,new Vector2(0,142),new Vector2(440,42));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.4f,0.9f,1f); tit.alignment = TextAlignmentOptions.Center;
        MkTxt(hud,"Text_Fuerza",    "Fuerza: 0,0 N",  36,new Vector2(0, 82),new Vector2(440,38));
        MkTxt(hud,"Text_Masa",      "Masa: 1,0 kg",   36,new Vector2(0, 32),new Vector2(440,38));
        MkTxt(hud,"Text_Aceleracion","Acel: 0,00 m/s2",36,new Vector2(0,-18),new Vector2(440,38));
        MkTxt(hud,"Text_Velocidad", "Vel: 0,00 m/s",  36,new Vector2(0,-68),new Vector2(440,38));
        MkTxt(hud,"Text_Distancia", "Dist: 0,00 m",   36,new Vector2(0,-118),new Vector2(440,38));
    }

    void BuildBarraInferior(GameObject cvs)
    {
        var barra = UIFactory.Pnl(cvs,"BarraBottom",new Vector2(0.5f,0),new Vector2(0.5f,0),new Vector2(0,55),new Vector2(1250,90),new Color(0.06f,0.06f,0.1f,0.94f));
        var lbl = MkTxt(barra,"Text_BarraLabel","FUERZA",31,new Vector2(-500,0),new Vector2(115,42));
        lbl.fontStyle = FontStyles.Bold; lbl.color = Color.yellow; lbl.alignment = TextAlignmentOptions.Center;
        var hint = MkTxt(barra,"Text_BarraHint","[BOTON]",22,new Vector2(-378,0),new Vector2(125,42));
        hint.color = new Color(1f,1f,0f,0.65f); hint.alignment = TextAlignmentOptions.Center;
        UIFactory.Sld(barra,"Slider_Fuerza",new Vector2(-140,0),new Vector2(280,34));
        var numF = MkTxt(barra,"Text_FuerzaNum","0 N",35,new Vector2(30,0),new Vector2(100,44));
        numF.fontStyle = FontStyles.Bold; numF.color = new Color(1f,0.55f,0.1f); numF.alignment = TextAlignmentOptions.Center;
        var bye = BtnSimple(barra,"Boton_YaExplore_Panel","Ya explore",new Vector2(255,0),new Vector2(210,64),new Color(0.15f,0.55f,0.15f));
        bye.GetComponent<Button>().onClick.AddListener(() => { var ui=FindAnyObjectByType<UIManager>(); if(ui!=null)ui.OnBotonYaExplore(); });
        bye.SetActive(false);
        var rst = BtnSimple(barra,"Boton_Reiniciar","Reiniciar",new Vector2(505,0),new Vector2(180,64),new Color(0.5f,0.12f,0.12f));
        rst.GetComponent<Button>().onClick.AddListener(() => { var exp=FindAnyObjectByType<ExperimentoController>(); if(exp!=null)exp.ReiniciarBloques(); });
    }
}
