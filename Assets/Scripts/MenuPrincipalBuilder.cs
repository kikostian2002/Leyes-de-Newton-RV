using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

[DefaultExecutionOrder(-100)]
public class MenuPrincipalBuilder : MonoBehaviour
{
    void Awake()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<InputSystemUIInputModule>();
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        BuildUI();
        Destroy(this);
    }

    void BuildUI()
    {
        GameObject cvs = new GameObject("Canvas_Menu");
        Canvas c = cvs.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 10;
        CanvasScaler sc = cvs.AddComponent<CanvasScaler>();
        sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        sc.referenceResolution = new Vector2(1920, 1080);
        sc.matchWidthOrHeight = 0.5f;
        cvs.AddComponent<GraphicRaycaster>();

        GameObject fondo = new GameObject("Fondo");
        fondo.transform.SetParent(cvs.transform, false);
        fondo.AddComponent<Image>().color = new Color(0.04f, 0.06f, 0.12f, 0.88f);
        var fRT = fondo.GetComponent<RectTransform>();
        fRT.anchorMin = Vector2.zero; fRT.anchorMax = Vector2.one;
        fRT.offsetMin = Vector2.zero; fRT.offsetMax = Vector2.zero;

        Txt(cvs,"Text_Logo","FISICA INTERACTIVA",24,new Vector2(0,460),new Vector2(900,36),
            new Color(0.5f,0.8f,1f),FontStyles.Normal,TextAlignmentOptions.Center);
        Txt(cvs,"Text_Titulo","Leyes de Newton",62,new Vector2(0,360),new Vector2(1000,90),
            Color.white,FontStyles.Bold,TextAlignmentOptions.Center);
        Txt(cvs,"Text_Sub","Laboratorio Virtual de Fisica",26,new Vector2(0,295),new Vector2(900,36),
            new Color(0.7f,0.85f,1f),FontStyles.Normal,TextAlignmentOptions.Center);

        var lin = new GameObject("Linea"); lin.transform.SetParent(cvs.transform,false);
        lin.AddComponent<Image>().color = new Color(0.4f,0.7f,1f,0.5f);
        var lrt = lin.GetComponent<RectTransform>();
        lrt.anchorMin=new Vector2(0.5f,0.5f); lrt.anchorMax=new Vector2(0.5f,0.5f);
        lrt.anchoredPosition=new Vector2(0,240); lrt.sizeDelta=new Vector2(600,2);

        Txt(cvs,"Text_Inst","Selecciona el modulo que deseas explorar:",28,
            new Vector2(0,195),new Vector2(1000,40),
            new Color(0.8f,0.8f,0.8f),FontStyles.Normal,TextAlignmentOptions.Center);

        // Orden: Primera (-600) | Segunda (0) | Tercera (+600).
        // Primera Ley la agrega MenuExtra1raLey.cs en X=-600.
        CrearBoton(cvs,"Btn_2daLey","Segunda Ley de Newton","F = m x a",
            "Explora como la fuerza, masa y aceleracion\nse relacionan entre si.",
            new Vector2(0,-10),new Color(0.1f,0.35f,0.7f),new Color(0.15f,0.5f,1f),"2da_Ley");

        CrearBoton(cvs,"Btn_3raLey","Tercera Ley de Newton","Accion y Reaccion",
            "Descubre como cada accion genera\nuna reaccion igual y opuesta.",
            new Vector2(600,-10),new Color(0.1f,0.45f,0.2f),new Color(0.15f,0.65f,0.3f),"3ra_Ley");

        Txt(cvs,"Text_Cred","Modulo educativo interactivo - Unity 6 URP",16,
            new Vector2(0,-460),new Vector2(800,24),
            new Color(0.5f,0.5f,0.5f),FontStyles.Normal,TextAlignmentOptions.Center);
    }

    void CrearBoton(GameObject cvs,string nombre,string titulo,string formula,
        string desc,Vector2 pos,Color cBase,Color cHover,string escena)
    {
        var go = new GameObject(nombre); go.transform.SetParent(cvs.transform,false);
        var img = go.AddComponent<Image>(); img.color = cBase;
        var btn = go.AddComponent<Button>();
        var col = btn.colors;
        col.normalColor=cBase; col.highlightedColor=cHover; col.pressedColor=cBase*0.7f;
        btn.colors=col;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin=new Vector2(0.5f,0.5f); rt.anchorMax=new Vector2(0.5f,0.5f);
        rt.pivot=new Vector2(0.5f,0.5f); rt.anchoredPosition=pos; rt.sizeDelta=new Vector2(520,340);

        var borde = new GameObject("Borde"); borde.transform.SetParent(go.transform,false);
        borde.AddComponent<Image>().color=cHover;
        var brt=borde.GetComponent<RectTransform>();
        brt.anchorMin=new Vector2(0,1); brt.anchorMax=new Vector2(1,1);
        brt.pivot=new Vector2(0.5f,1); brt.offsetMin=new Vector2(0,-6); brt.offsetMax=Vector2.zero;

        // Fuente subida y descripcion en negrita (mas legible, mejor para
        // astigmatismo: trazos gruesos se distinguen mas facil).
        TxtH(go,"Tit",titulo,36,new Vector2(0,110),new Vector2(490,54),Color.white,FontStyles.Bold);
        TxtH(go,"Formula",formula,42,new Vector2(0,48),new Vector2(490,58),cHover,FontStyles.Bold);
        TxtH(go,"Desc",desc,29,new Vector2(0,-48),new Vector2(490,115),new Color(0.9f,0.94f,1f),FontStyles.Bold);
        TxtH(go,"BtnTxt","Comenzar  >",26,new Vector2(0,-142),new Vector2(260,46),Color.white,FontStyles.Bold);

        string sn=escena;
        btn.onClick.AddListener(()=>SceneManager.LoadScene(sn));
    }

    void Txt(GameObject p,string n,string t,int s,Vector2 pos,Vector2 sz,Color c,FontStyles fs,TextAlignmentOptions al)
    {
        var go=new GameObject(n); go.transform.SetParent(p.transform,false);
        var tmp=go.AddComponent<TextMeshProUGUI>();
        tmp.text=t; tmp.fontSize=s; tmp.color=c; tmp.fontStyle=fs; tmp.alignment=al; tmp.enableWordWrapping=true;
        var rt=go.GetComponent<RectTransform>();
        rt.anchorMin=new Vector2(0.5f,0.5f); rt.anchorMax=new Vector2(0.5f,0.5f);
        rt.pivot=new Vector2(0.5f,0.5f); rt.anchoredPosition=pos; rt.sizeDelta=sz;
    }

    void TxtH(GameObject p,string n,string t,int s,Vector2 pos,Vector2 sz,Color c,FontStyles fs)
    {
        var go=new GameObject(n); go.transform.SetParent(p.transform,false);
        var tmp=go.AddComponent<TextMeshProUGUI>();
        tmp.text=t; tmp.fontSize=s; tmp.color=c; tmp.fontStyle=fs;
        tmp.alignment=TextAlignmentOptions.Center; tmp.enableWordWrapping=true;
        var rt=go.GetComponent<RectTransform>();
        rt.anchorMin=new Vector2(0.5f,0.5f); rt.anchorMax=new Vector2(0.5f,0.5f);
        rt.pivot=new Vector2(0.5f,0.5f); rt.anchoredPosition=pos; rt.sizeDelta=sz;
    }
}
