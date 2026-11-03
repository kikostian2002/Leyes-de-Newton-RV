using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Video;

public static partial class Canvas1Builder
{
    static void BuildBotonMenu(GameObject cvs)
    {
        var btn = Btn(cvs,"Boton_MenuPrincipal","Menu principal",new Vector2(0,-40),new Vector2(280,60),new Color(0.3f,0.2f,0.1f));
        var rt = btn.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,1f); rt.anchorMax = new Vector2(0.5f,1f); rt.pivot = new Vector2(0.5f,1f);
        btn.onClick.AddListener(() => { UnityEngine.SceneManagement.SceneManager.LoadScene("MenuPrincipal"); });
    }

    static void BuildBarraFuerza(GameObject cvs, ExperimentoController1 exp, UI1Manager ui)
    {
        var barra = Pnl(cvs,"BarraBottom",new Vector2(0.5f,0),new Vector2(0.5f,0),new Vector2(0,58),new Vector2(1100,100),new Color(0.06f,0.06f,0.1f,0.94f));
        var lbl = Mk(barra,"Text_FLabel","FUERZA",30,new Vector2(-420,0),new Vector2(170,44));
        lbl.fontStyle = FontStyles.Bold; lbl.color = Color.yellow; lbl.alignment = TextAlignmentOptions.Center;
        var sld = Sld(barra,"Slider_Fuerza",new Vector2(-160,0),new Vector2(280,36));
        var numF = Mk(barra,"Text_FNum","0 N",34,new Vector2(50,0),new Vector2(120,46));
        numF.fontStyle = FontStyles.Bold; numF.color = new Color(1f,0.55f,0.1f); numF.alignment = TextAlignmentOptions.Center;
        var rst = Btn(barra,"Boton_Reiniciar","Reiniciar",new Vector2(310,0),new Vector2(190,68),new Color(0.5f,0.12f,0.12f));
        rst.onClick.AddListener(() => { if (exp != null) exp.ReiniciarTodos(); });

        var bYa = Btn(cvs,"Boton_YaExplore","Ya explore >",new Vector2(0,158),new Vector2(260,68),new Color(0.15f,0.5f,0.2f));
        var byrt = bYa.GetComponent<RectTransform>();
        byrt.anchorMin = new Vector2(0.5f,0); byrt.anchorMax = new Vector2(0.5f,0);
        byrt.pivot = new Vector2(0.5f,0); byrt.anchoredPosition = new Vector2(0,158);
        bYa.onClick.AddListener(() => { if (GM1.Instance != null) GM1.Instance.OnYaExplore(); });
        bYa.gameObject.SetActive(false);

        if (exp != null) { exp.barraFuerza = sld; exp.textFuerzaNum = numF; }
        if (ui != null) ui.botonYaExplore = bYa;
    }

    static void BuildBienvenida(GameObject cvs, UI1Manager ui)
    {
        var pf = Pnl(cvs,"Panel_Bienvenida",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(940,660),new Color(0.04f,0.07f,0.14f,0.97f));
        var tit = Mk(pf,"Text_BienTit","BIENVENIDO AL LABORATORIO",36,new Vector2(0,275),new Vector2(880,50));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.4f,0.9f,1f); tit.alignment = TextAlignmentOptions.Center;
        var sub = Mk(pf,"Text_BienSub","Primera Ley de Newton - Inercia",26,new Vector2(0,222),new Vector2(880,36));
        sub.fontStyle = FontStyles.Bold; sub.color = new Color(0.7f,0.7f,1f); sub.alignment = TextAlignmentOptions.Center;
        var desc = Mk(pf,"Text_BienDesc",
            "3 objetos en distintas superficies:\nRugosa (frena rapido)  |  Lisa (frena lento)  |  Sin friccion (no frena)\n\n" +
            "CONTROLES:\nMira el objeto y hace clic para seleccionarlo\n" +
            "Clic de nuevo (mirandolo) para cargar fuerza - sube sola\n" +
            "Clic otra vez para empujarlo\n\n" +
            "Completa los 3 retos del costado. Cuando termines,\nusa el boton verde de abajo.",
            26,new Vector2(0,10),new Vector2(870,380));
        desc.fontStyle = FontStyles.Bold; desc.alignment = TextAlignmentOptions.Center; desc.lineSpacing = 4f;
        var b = Btn(pf,"Boton_Entendido","Entendido, explorar",new Vector2(0,-275),new Vector2(360,70),new Color(0.2f,0.55f,1f));
        b.onClick.AddListener(() => { if (GM1.Instance != null) GM1.Instance.OnEntendidoExplorar(); });
        if (ui != null) { ui.panelBienvenida = pf; ui.botonEntendido = b; }
    }

    static void BuildTeoria(GameObject cvs, UI1Manager ui)
    {
        var pt = Pnl(cvs,"Panel_Teoria",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(1250,700),new Color(0.05f,0.06f,0.15f,0.97f));
        var tit = Mk(pt,"Text_TeoTit","PRIMERA LEY DE NEWTON",36,new Vector2(0,300),new Vector2(1180,46));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.4f,0.9f,1f); tit.alignment = TextAlignmentOptions.Center;

        var videoGO = new GameObject("VideoPanel");
        videoGO.transform.SetParent(pt.transform,false);
        var rawImg = videoGO.AddComponent<RawImage>();
        var vrt = videoGO.GetComponent<RectTransform>();
        vrt.anchorMin = new Vector2(0.5f,0.5f); vrt.anchorMax = new Vector2(0.5f,0.5f); vrt.pivot = new Vector2(0.5f,0.5f);
        vrt.anchoredPosition = new Vector2(-300,-20); vrt.sizeDelta = new Vector2(620,420);
        var vp = Object.FindAnyObjectByType<VideoPlayer>();
        if (vp != null && vp.targetTexture != null) rawImg.texture = vp.targetTexture;
        else rawImg.color = new Color(0.05f,0.05f,0.08f);

        var ley = Mk(pt,"Text_TeoLey","Un cuerpo en reposo permanece en reposo,\ny un cuerpo en movimiento continua en\nmovimiento con velocidad constante,\na menos que actue sobre el una FUERZA NETA.",24,new Vector2(330,150),new Vector2(560,190));
        ley.fontStyle = FontStyles.Bold; ley.color = new Color(1f,0.9f,0.3f); ley.alignment = TextAlignmentOptions.Center;

        // Antes se superponian (centro en 215 y 430, con 330 de ancho cada
        // uno = se pisaban 115 unidades). Separados a 140 y 490, con 20
        // de margen limpio entre los dos.
        var c1 = Mk(pt,"Text_Inercia","INERCIA\nResistencia al cambio",22,new Vector2(140,-30),new Vector2(330,80));
        c1.fontStyle = FontStyles.Bold; c1.alignment = TextAlignmentOptions.Center; c1.color = new Color(0.6f,0.8f,1f);
        var c2 = Mk(pt,"Text_FNeta","FUERZA NETA\nCausa del cambio",22,new Vector2(490,-30),new Vector2(330,80));
        c2.fontStyle = FontStyles.Bold; c2.alignment = TextAlignmentOptions.Center; c2.color = new Color(1f,0.6f,0.5f);

        var btnSig = Btn(pt,"Boton_TeoContinuar","Ver desafios >",new Vector2(0,-300),new Vector2(340,64),new Color(0.2f,0.5f,0.9f));
        btnSig.onClick.AddListener(() => { if (GM1.Instance != null) GM1.Instance.IniciarDesafios(); });
        if (ui != null) ui.panelTeoria = pt;
        pt.SetActive(false);
    }

    static void BuildInstruccion(GameObject cvs, UI1Manager ui)
    {
        var pi = Pnl(cvs,"Panel_Instruccion",new Vector2(0.5f,1f),new Vector2(0.5f,1f),new Vector2(0,-70),new Vector2(1200,130),new Color(0.04f,0.16f,0.06f,0.95f));
        var t = Mk(pi,"Text_Instruccion","",24,Vector2.zero,new Vector2(1150,110));
        t.fontStyle = FontStyles.Bold; t.alignment = TextAlignmentOptions.Center;
        if (ui != null) { ui.panelInstruccion = pi; ui.textInstruccion = t; }
        pi.SetActive(false);
    }
}
