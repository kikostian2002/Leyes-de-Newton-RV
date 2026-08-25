using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static partial class Canvas3BuilderPaneles
{
    static void BuildObservacion(GameObject cvs, UI3Manager ui)
    {
        var po = Canvas3Builder.Pnl(cvs,"Panel_Observacion",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(850,640),new Color(0.06f,0.06f,0.16f,0.97f));
        var tit = Canvas3Builder.Mk(po,"Text_ObsTit","OBSERVACION GUIADA",30,new Vector2(0,272),new Vector2(800,42));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.4f,0.9f,1f); tit.alignment = TextAlignmentOptions.Center;
        var t = Canvas3Builder.Mk(po,"Text_Obs","",22,new Vector2(0,10),new Vector2(800,460));
        t.alignment = TextAlignmentOptions.TopLeft; t.lineSpacing = 4f;
        var b = Canvas3Builder.Btn(po,"Btn_IrRef","Ir a la teoria >",new Vector2(0,-280),new Vector2(280,60),new Color(0.45f,0.15f,0.75f));
        b.onClick.AddListener(() => { if(GM3.Instance!=null)GM3.Instance.IniciarReflexion(); });
        if (ui != null) { ui.panelObservacion = po; ui.textObservacion = t; }
        po.SetActive(false);
    }

    static void BuildReflexion(GameObject cvs, UI3Manager ui)
    {
        var pr = Canvas3Builder.Pnl(cvs,"Panel_Reflexion",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(1200,700),new Color(0.07f,0.04f,0.16f,0.97f));
        var tit = Canvas3Builder.Mk(pr,"Text_RefTit","TERCERA LEY DE NEWTON",32,new Vector2(0,318),new Vector2(1150,44));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.8f,0.5f,1f); tit.alignment = TextAlignmentOptions.Center;
        var videoGO = new GameObject("VideoPanel");
        videoGO.transform.SetParent(pr.transform,false);
        var rawImg = videoGO.AddComponent<RawImage>();
        var vrt = videoGO.GetComponent<RectTransform>();
        vrt.anchorMin = new Vector2(0.5f,0.5f); vrt.anchorMax = new Vector2(0.5f,0.5f); vrt.pivot = new Vector2(0.5f,0.5f);
        vrt.anchoredPosition = new Vector2(-310,15); vrt.sizeDelta = new Vector2(520,300);
        var vp = Object.FindAnyObjectByType<UnityEngine.Video.VideoPlayer>();
        if (vp != null && vp.targetTexture != null) rawImg.texture = vp.targetTexture;
        else rawImg.color = new Color(0.05f,0.05f,0.08f);
        var t = Canvas3Builder.Mk(pr,"Text_Ref","",22,new Vector2(300,15),new Vector2(560,480));
        t.alignment = TextAlignmentOptions.TopLeft; t.lineSpacing = 3f;
        var b = Canvas3Builder.Btn(pr,"Btn_IrEval","Ir a la evaluacion >",new Vector2(0,-302),new Vector2(300,58),new Color(0.2f,0.5f,0.9f));
        b.onClick.AddListener(() => { if(GM3.Instance!=null)GM3.Instance.IniciarEvaluacionPractica(); });
        if (ui != null) { ui.panelReflexion = pr; ui.textReflexion = t; }
        pr.SetActive(false);
    }

    static void BuildEvaluacion(GameObject cvs, UI3Manager ui)
    {
        var pe = Canvas3Builder.Pnl(cvs,"Panel_Evaluacion",new Vector2(0f,0.5f),new Vector2(0f,0.5f),new Vector2(225,0),new Vector2(440,600),new Color(0.1f,0.04f,0.04f,0.95f));
        var tit = Canvas3Builder.Mk(pe,"Text_EvalTit","DESAFIOS",28,new Vector2(0,258),new Vector2(415,38));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(1f,0.5f,0.15f); tit.alignment = TextAlignmentOptions.Center;
        var t = Canvas3Builder.Mk(pe,"Text_Eval","",20,new Vector2(0,20),new Vector2(415,410));
        t.alignment = TextAlignmentOptions.TopLeft; t.lineSpacing = 4f;
        var fb = Canvas3Builder.Mk(pe,"Text_FbEval","",18,new Vector2(0,-210),new Vector2(415,70));
        fb.color = new Color(0.3f,1f,0.4f); fb.alignment = TextAlignmentOptions.TopLeft;
        var b = Canvas3Builder.Btn(pe,"Btn_Quiz3","Evaluacion teorica >",new Vector2(0,-272),new Vector2(300,56),new Color(0.2f,0.3f,0.7f));
        b.onClick.AddListener(() => { if(GM3.Instance!=null)GM3.Instance.IniciarEvaluacionTeorica(); });
        if (ui != null) { ui.panelEvaluacion = pe; ui.textEvaluacion = t; ui.textFeedbackEval = fb; }
        pe.SetActive(false);
    }
}
