using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static partial class Canvas1Builder
{
    static void BuildObsReflEvalCompleto(GameObject cvs, UI1Manager ui)
    {
        BuildDesafiosResumen(cvs, ui);
    }

    static void BuildDesafiosResumen(GameObject cvs, UI1Manager ui)
    {
        var pd = Pnl(cvs,"Panel_Desafios",new Vector2(1f,0.5f),new Vector2(1f,0.5f),new Vector2(-255,20),new Vector2(490,600),new Color(0.1f,0.04f,0.04f,0.95f));
        var tit = Mk(pd,"Text_DesTit","DESAFIOS",30,new Vector2(0,255),new Vector2(450,40));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(1f,0.5f,0.15f); tit.alignment = TextAlignmentOptions.Center;
        var sub = Mk(pd,"Text_DesSub","Empuja cada objeto y observa:",19,new Vector2(0,215),new Vector2(450,30));
        sub.fontStyle = FontStyles.Bold; sub.alignment = TextAlignmentOptions.Center; sub.color = new Color(0.8f,0.8f,0.8f);

        string[] textos = {
            "1. RUGOSA: empujala y mide\ncuanto recorre antes de\ndetenerse por la friccion.",
            "2. LISA: empujala con fuerza\nparecida. Recorre mas lejos\nque la rugosa? Por que?",
            "3. SIN FRICCION: empujala\ny observa si en algun momento\nse detiene sola."
        };
        float[] textY = { 150f, 15f, -120f };
        float[] checkY = { 85f, -50f, -185f };
        var checks = new TextMeshProUGUI[3];
        for (int i = 0; i < 3; i++)
        {
            var linea = Mk(pd,"DesResumen"+i,textos[i],20,new Vector2(0,textY[i]),new Vector2(450,90));
            linea.fontStyle = FontStyles.Bold; linea.alignment = TextAlignmentOptions.TopLeft; linea.lineSpacing = 3f;
            var chk = Mk(pd,"DesCheck"+i,"Pendiente",20,new Vector2(0,checkY[i]),new Vector2(450,32));
            chk.fontStyle = FontStyles.Bold; chk.alignment = TextAlignmentOptions.Center;
            chk.color = new Color(1f,0.6f,0.3f);
            checks[i] = chk;
        }

        var b = Btn(pd,"Boton_DesContinuar","Evaluacion teorica >",new Vector2(0,-265),new Vector2(440,60),new Color(0.2f,0.3f,0.7f));
        b.onClick.AddListener(() => { if (GM1.Instance != null) GM1.Instance.IniciarEvaluacion(); });

        if (ui != null) { ui.panelDesafios = pd; ui.checksDesafiosResumen = checks; }
        pd.SetActive(false);
    }
}
