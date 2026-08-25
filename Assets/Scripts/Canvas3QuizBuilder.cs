using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class Canvas3QuizBuilder
{
    public static void Build(GameObject cvs, Quiz3Teorico q3)
    {
        var pq = new GameObject("Panel_Quiz3");
        pq.transform.SetParent(cvs.transform, false);
        pq.AddComponent<Image>().color = new Color(0.05f,0.08f,0.18f,0.98f);
        var rt = pq.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
        rt.pivot = new Vector2(0.5f,0.5f); rt.anchoredPosition = Vector2.zero; rt.sizeDelta = new Vector2(920,680);

        var num = Canvas3Builder.Mk(pq,"Text_Q3Num","Pregunta 1/5",26,new Vector2(0,305),new Vector2(860,32));
        num.color = new Color(0.6f,0.6f,0.8f); num.alignment = TextAlignmentOptions.Center;
        q3.textNumero = num;

        var preg = Canvas3Builder.Mk(pq,"Text_Q3Preg","",30,new Vector2(0,195),new Vector2(850,130));
        preg.fontStyle = FontStyles.Bold; preg.alignment = TextAlignmentOptions.Center;
        preg.lineSpacing = 4f;
        q3.textPregunta = preg;

        string[] letras = {"A","B","C","D"};
        float[] posY = {60f,-15f,-90f,-165f};
        q3.botonesOpciones = new Button[4];
        q3.textsOpciones = new TextMeshProUGUI[4];

        for (int i = 0; i < 4; i++)
        {
            int idx = i;
            var bg = new GameObject("Btn_Q3_"+letras[i]);
            bg.transform.SetParent(pq.transform, false);
            bg.AddComponent<Image>().color = new Color(0.15f,0.15f,0.28f);
            var btn = bg.AddComponent<Button>();
            var brt = bg.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0.5f,0.5f); brt.anchorMax = new Vector2(0.5f,0.5f);
            brt.pivot = new Vector2(0.5f,0.5f); brt.anchoredPosition = new Vector2(0,posY[i]); brt.sizeDelta = new Vector2(860,64);
            var txt = Canvas3Builder.Mk(bg,"Txt_"+letras[i],letras[i]+". opcion",25,Vector2.zero,new Vector2(830,58));
            txt.alignment = TextAlignmentOptions.Left;
            btn.onClick.AddListener(() => { if(Quiz3Teorico.Instance!=null) Quiz3Teorico.Instance.Responder(idx); });
            q3.botonesOpciones[i] = btn;
            q3.textsOpciones[i] = txt;
        }

        var pfb = new GameObject("Panel_Q3Feedback");
        pfb.transform.SetParent(pq.transform, false);
        pfb.AddComponent<Image>().color = new Color(0,0,0,0);
        var fbrt = pfb.GetComponent<RectTransform>();
        fbrt.anchorMin = new Vector2(0.5f,0.5f); fbrt.anchorMax = new Vector2(0.5f,0.5f);
        fbrt.pivot = new Vector2(0.5f,0.5f); fbrt.anchoredPosition = new Vector2(0,-238); fbrt.sizeDelta = new Vector2(860,50);
        var fbt = Canvas3Builder.Mk(pfb,"Text_Q3Fb","",24,Vector2.zero,new Vector2(850,46));
        fbt.alignment = TextAlignmentOptions.Center; fbt.fontStyle = FontStyles.Bold;
        q3.panelFeedback = pfb; q3.textFeedback = fbt;
        pfb.SetActive(false);

        var bSig = Canvas3Builder.Btn(pq,"Btn_Q3Sig","Siguiente >",new Vector2(320,-305),new Vector2(240,60),new Color(0.2f,0.5f,0.9f));
        bSig.onClick.AddListener(() => { if(Quiz3Teorico.Instance!=null) Quiz3Teorico.Instance.Siguiente(); });
        q3.botonSiguiente = bSig;
        bSig.gameObject.SetActive(false);

        pq.SetActive(false);
        q3.panelQuiz = pq;

        var pres = new GameObject("Panel_Q3Resultado");
        pres.transform.SetParent(cvs.transform, false);
        pres.AddComponent<Image>().color = new Color(0.04f,0.07f,0.14f,0.98f);
        var rrt = pres.GetComponent<RectTransform>();
        rrt.anchorMin = new Vector2(0.5f,0.5f); rrt.anchorMax = new Vector2(0.5f,0.5f);
        rrt.pivot = new Vector2(0.5f,0.5f); rrt.anchoredPosition = Vector2.zero; rrt.sizeDelta = new Vector2(680,460);
        var res = Canvas3Builder.Mk(pres,"Text_Q3Res","",28,new Vector2(0,60),new Vector2(620,300));
        res.alignment = TextAlignmentOptions.Center; res.lineSpacing = 7f;
        q3.textResultado = res;
        var bRe = Canvas3Builder.Btn(pres,"Btn_Q3Re","Intentar de nuevo",new Vector2(-115,-175),new Vector2(250,58),new Color(0.5f,0.15f,0.15f));
        bRe.onClick.AddListener(() => { if(Quiz3Teorico.Instance!=null) Quiz3Teorico.Instance.Reintentar(); });
        q3.botonReintentar = bRe;
        var bCe = Canvas3Builder.Btn(pres,"Btn_Q3Ce","Cerrar",new Vector2(115,-175),new Vector2(190,58),new Color(0.2f,0.2f,0.2f));
        bCe.onClick.AddListener(() => { if(Quiz3Teorico.Instance!=null) Quiz3Teorico.Instance.Cerrar(); });
        pres.SetActive(false);
        q3.panelResultado = pres;
    }
}
