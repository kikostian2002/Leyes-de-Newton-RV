using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public static partial class Canvas3BuilderPaneles
{
    public static void Build(GameObject cvs, UI3Manager ui)
    {
        BuildHipotesis(cvs, ui); BuildExploracion(cvs, ui); BuildResultadoEst(cvs, ui);
        BuildObservacion(cvs, ui); BuildReflexion(cvs, ui); BuildEvaluacion(cvs, ui);
    }

    static void BuildHipotesis(GameObject cvs, UI3Manager ui)
    {
        var pf = Canvas3Builder.Pnl(cvs,"Panel_Hipotesis",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(880,700),new Color(0.04f,0.07f,0.14f,0.97f));
        var tit = Canvas3Builder.Mk(pf,"Text_HipTit","BIENVENIDO AL LABORATORIO",30,new Vector2(0,300),new Vector2(820,42));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.4f,0.9f,1f); tit.alignment = TextAlignmentOptions.Center;
        var sub = Canvas3Builder.Mk(pf,"Text_HipSub","Tercera Ley de Newton - Accion y Reaccion",21,new Vector2(0,258),new Vector2(820,30));
        sub.color = new Color(0.7f,0.7f,1f); sub.alignment = TextAlignmentOptions.Center;
        var desc = Canvas3Builder.Mk(pf,"Text_HipDesc","Encontraras tres estaciones:\nCarritos con resorte  |  Astronautas  |  Globo impulsado\n\nAntes de comenzar responde:",19,new Vector2(0,180),new Vector2(810,110));
        desc.alignment = TextAlignmentOptions.Center;
        var preg = Canvas3Builder.Mk(pf,"Text_HipPrg","Cuando dos objetos interactuan, cual ejerce mayor fuerza?",22,new Vector2(0,80),new Vector2(810,60));
        preg.fontStyle = FontStyles.Bold; preg.color = new Color(1f,0.9f,0.4f); preg.alignment = TextAlignmentOptions.Center;
        string[] opts = {"El objeto mas pesado","El objeto mas ligero","Ambos ejercen la misma fuerza"};
        float[] posY = {0f,-74f,-148f};
        Color[] cols = {new Color(0.2f,0.15f,0.4f),new Color(0.15f,0.2f,0.4f),new Color(0.1f,0.2f,0.35f)};
        for (int i = 0; i < 3; i++)
        {
            int idx = i;
            var b = Canvas3Builder.Btn(pf,"BtnHip_"+i,opts[i],new Vector2(0,posY[i]),new Vector2(560,64),cols[i]);
            b.onClick.AddListener(() => { if(GM3.Instance!=null) GM3.Instance.GuardarHipotesis(idx); });
        }
        if (ui != null) ui.panelHipotesis = pf;
        pf.SetActive(false);
    }

    static void BuildExploracion(GameObject cvs, UI3Manager ui)
    {
        var pe = Canvas3Builder.Pnl(cvs,"Panel_Exploracion",new Vector2(0.5f,1f),new Vector2(0.5f,1f),new Vector2(0,-58),new Vector2(1000,90),new Color(0.04f,0.1f,0.2f,0.95f));
        var t = Canvas3Builder.Mk(pe,"Text_Exp","Explora el laboratorio. Haz CLIC en los botones de abajo para activar cada estacion.",22,Vector2.zero,new Vector2(960,75));
        t.alignment = TextAlignmentOptions.Center;
        var barra = Canvas3Builder.Pnl(cvs,"Barra_Estaciones",new Vector2(0.5f,0f),new Vector2(0.5f,0f),new Vector2(0,45),new Vector2(1500,78),new Color(0.06f,0.06f,0.12f,0.94f));
        var b1 = Canvas3Builder.Btn(barra,"Btn_Est1","Carritos",new Vector2(-620,0),new Vector2(160,64),new Color(0.1f,0.2f,0.6f));
        b1.onClick.AddListener(() => { var e=Object.FindAnyObjectByType<Est1_Carritos>(); if(e!=null)e.Activar(); });
        var b2 = Canvas3Builder.Btn(barra,"Btn_Est2","Astronautas",new Vector2(-440,0),new Vector2(180,64),new Color(0.3f,0.1f,0.35f));
        b2.onClick.AddListener(() => { var e=Object.FindAnyObjectByType<Est2_Astronautas>(); if(e!=null)e.Activar(); });
        var b3 = Canvas3Builder.Btn(barra,"Btn_Est3","Globo",new Vector2(-248,0),new Vector2(150,64),new Color(0.1f,0.35f,0.1f));
        b3.onClick.AddListener(() => { var e=Object.FindAnyObjectByType<Est3_Globo>(); if(e!=null)e.Activar(); });
        var bRe = Canvas3Builder.Btn(barra,"Btn_Reiniciar","Reiniciar",new Vector2(-55,0),new Vector2(150,64),new Color(0.45f,0.1f,0.1f));
        bRe.onClick.AddListener(() => {
            var e1=Object.FindAnyObjectByType<Est1_Carritos>(); if(e1!=null)e1.Reiniciar();
            var e2=Object.FindAnyObjectByType<Est2_Astronautas>(); if(e2!=null)e2.Reiniciar();
            var e3=Object.FindAnyObjectByType<Est3_Globo>(); if(e3!=null)e3.Reiniciar();
        });
        var bSig = Canvas3Builder.Btn(barra,"Btn_VerObs","Observacion guiada >",new Vector2(150,0),new Vector2(235,64),new Color(0.15f,0.45f,0.15f));
        bSig.onClick.AddListener(() => { if(GM3.Instance!=null)GM3.Instance.IniciarObservacionGuiada(); });
        var bMenu = Canvas3Builder.Btn(barra,"Btn_MenuPrincipal","Menu principal",new Vector2(400,0),new Vector2(230,64),new Color(0.3f,0.2f,0.1f));
        bMenu.onClick.AddListener(() => { SceneManager.LoadScene("MenuPrincipal"); });
        if (ui != null) ui.panelExploracion = pe;
        pe.SetActive(false);
    }

    static void BuildResultadoEst(GameObject cvs, UI3Manager ui)
    {
        var pr = Canvas3Builder.Pnl(cvs,"Panel_ResultadoEst",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(760,540),new Color(0.04f,0.12f,0.08f,0.97f));
        var tit = Canvas3Builder.Mk(pr,"Text_ResTit","RESULTADO",28,new Vector2(0,232),new Vector2(700,38));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.5f,1f,0.6f); tit.alignment = TextAlignmentOptions.Center;
        var t = Canvas3Builder.Mk(pr,"Text_ResultadoEst","",26,new Vector2(0,-10),new Vector2(700,340));
        t.alignment = TextAlignmentOptions.Center; t.lineSpacing = 4f;
        var b = Canvas3Builder.Btn(pr,"Btn_ResContinuar","Continuar >",new Vector2(0,-232),new Vector2(260,62),new Color(0.15f,0.5f,0.25f));
        b.onClick.AddListener(() => { if (UI3Manager.Instance != null) UI3Manager.Instance.OcultarResultadoEst(); });
        if (ui != null) { ui.panelResultadoEst = pr; ui.textResultadoEst = t; }
        pr.SetActive(false);
    }
}
