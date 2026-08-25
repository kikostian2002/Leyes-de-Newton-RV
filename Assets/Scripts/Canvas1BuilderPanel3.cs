using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static partial class Canvas1Builder
{
    static void BuildEvaluacionYCompleto(GameObject cvs, UI1Manager ui)
    {
        var quiz = Object.FindAnyObjectByType<QuizModulo1>();

        var pe = Pnl(cvs,"Panel_Evaluacion",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(1050,700),new Color(0.14f,0.05f,0.05f,0.97f));
        var num = Mk(pe,"Text_QNum","Pregunta 1/3",26,new Vector2(0,300),new Vector2(980,34));
        num.fontStyle = FontStyles.Bold; num.color = new Color(0.85f,0.75f,0.75f); num.alignment = TextAlignmentOptions.Center;
        var preg = Mk(pe,"Text_QPreg","",30,new Vector2(0,195),new Vector2(960,140));
        preg.fontStyle = FontStyles.Bold; preg.alignment = TextAlignmentOptions.Center; preg.lineSpacing = 4f;

        var botones = new Button[4];
        var textos = new TextMeshProUGUI[4];
        float[] posY = {70f, 5f, -60f, -125f};
        for (int i = 0; i < 4; i++)
        {
            var b = Btn(pe,"BtnQ"+i,"",new Vector2(0,posY[i]),new Vector2(970,58),new Color(0.15f,0.15f,0.28f));
            var txt = b.GetComponentInChildren<TextMeshProUGUI>();
            txt.alignment = TextAlignmentOptions.Left; txt.fontSize = 24;
            int idx = i;
            b.onClick.AddListener(() => { if (QuizModulo1.Instance != null) QuizModulo1.Instance.Responder(idx); });
            botones[i] = b; textos[i] = txt;
        }

        var fb = Mk(pe,"Text_QFb","",24,new Vector2(0,-200),new Vector2(970,50));
        fb.fontStyle = FontStyles.Bold; fb.alignment = TextAlignmentOptions.Center;

        var btnSig = Btn(pe,"Boton_QSig","Siguiente >",new Vector2(320,-300),new Vector2(250,60),new Color(0.2f,0.5f,0.9f));
        btnSig.gameObject.SetActive(false);
        btnSig.onClick.AddListener(() => { if (QuizModulo1.Instance != null) QuizModulo1.Instance.Siguiente(); });

        if (quiz != null)
        {
            quiz.textNumero = num; quiz.textPregunta = preg;
            quiz.botonesOpciones = botones; quiz.textsOpciones = textos;
            quiz.textFeedback = fb; quiz.botonSiguiente = btnSig;
        }
        if (ui != null) ui.panelEvaluacion = pe;
        pe.SetActive(false);

        var pc = Pnl(cvs,"Panel_Completo",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),Vector2.zero,new Vector2(800,480),new Color(0.04f,0.14f,0.06f,0.97f));
        var titC = Mk(pc,"Text_CompTit","MODULO COMPLETADO!",34,new Vector2(0,155),new Vector2(740,50));
        titC.fontStyle = FontStyles.Bold; titC.color = new Color(0.4f,1f,0.5f); titC.alignment = TextAlignmentOptions.Center;
        var textoC = Mk(pc,"Text_CompScore","",30,new Vector2(0,0),new Vector2(680,160));
        textoC.fontStyle = FontStyles.Bold; textoC.alignment = TextAlignmentOptions.Center; textoC.lineSpacing = 6f;
        var btnMenu = Btn(pc,"Boton_CompMenu","Volver al menu",new Vector2(0,-175),new Vector2(300,64),new Color(0.3f,0.2f,0.1f));
        btnMenu.onClick.AddListener(() => { UnityEngine.SceneManagement.SceneManager.LoadScene("MenuPrincipal"); });
        if (ui != null) { ui.panelCompleto = pc; ui.textCompleto = textoC; }
        pc.SetActive(false);
    }
}
