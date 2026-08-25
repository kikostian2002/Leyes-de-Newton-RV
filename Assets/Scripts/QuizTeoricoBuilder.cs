using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class QuizTeoricoBuilder
{
    public static void Build(GameObject cvs, QuizTeorico qt)
    {
        GameObject pq = UIFactory.Pnl(cvs, "Panel_QuizTeorico",
            new Vector2(0.5f,0.5f), new Vector2(0.5f,0.5f),
            Vector2.zero, new Vector2(920, 680),
            new Color(0.05f, 0.08f, 0.18f, 0.98f));

        var num = Mk(pq,"Text_QuizNumero","Pregunta 1 / 5",27,new Vector2(0,305),new Vector2(860,34));
        num.color = new Color(0.6f,0.6f,0.8f); num.alignment = TextAlignmentOptions.Center;
        qt.textNumero = num;

        GameObject barFondo = new GameObject("BarProgreso");
        barFondo.transform.SetParent(pq.transform, false);
        barFondo.AddComponent<Image>().color = new Color(0.2f,0.2f,0.3f);
        var bfRT = barFondo.GetComponent<RectTransform>();
        bfRT.anchorMin = new Vector2(0.5f,0.5f); bfRT.anchorMax = new Vector2(0.5f,0.5f);
        bfRT.anchoredPosition = new Vector2(0,278); bfRT.sizeDelta = new Vector2(860,8);

        var enun = Mk(pq,"Text_QuizPregunta","",33,new Vector2(0,190),new Vector2(850,140));
        enun.fontStyle = FontStyles.Bold; enun.alignment = TextAlignmentOptions.Center;
        enun.lineSpacing = 5f;
        qt.textPregunta = enun;

        var sep = Mk(pq,"Sep","",14,new Vector2(0,108),new Vector2(840,2));
        sep.color = new Color(0.3f,0.3f,0.5f,0.5f);

        string[] letras = new string[]{"A","B","C","D"};
        float[] posY = new float[]{ 58f, -18f, -94f, -170f };
        qt.botonesOpciones = new Button[4];
        qt.textsOpciones = new TextMeshProUGUI[4];

        for (int i = 0; i < 4; i++)
        {
            int idx = i;
            GameObject btn = new GameObject("Btn_" + letras[i]);
            btn.transform.SetParent(pq.transform, false);
            var img = btn.AddComponent<Image>();
            img.color = new Color(0.15f,0.15f,0.28f);
            var b = btn.AddComponent<Button>();
            var cb = b.colors;
            cb.highlightedColor = new Color(0.25f,0.25f,0.45f);
            cb.pressedColor = new Color(0.1f,0.1f,0.2f);
            b.colors = cb;
            var rt = btn.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f,0.5f); rt.anchorMax = new Vector2(0.5f,0.5f);
            rt.pivot = new Vector2(0.5f,0.5f);
            rt.anchoredPosition = new Vector2(0, posY[i]);
            rt.sizeDelta = new Vector2(860, 66);

            var txt = Mk(btn, "Txt_" + letras[i], letras[i] + ". opcion", 27, Vector2.zero, new Vector2(830,60));
            txt.alignment = TextAlignmentOptions.Left;
            b.onClick.AddListener(() => { if (QuizTeorico.Instance != null) QuizTeorico.Instance.Responder(idx); });
            qt.botonesOpciones[i] = b;
            qt.textsOpciones[i] = txt;
        }

        GameObject pf = UIFactory.Pnl(pq,"Panel_QuizFeedback",
            new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),
            new Vector2(0,-238),new Vector2(860,50),
            new Color(0.05f,0.05f,0.1f,0f));
        var fb = Mk(pf,"Text_QuizFeedback","",27,Vector2.zero,new Vector2(850,46));
        fb.alignment = TextAlignmentOptions.Center; fb.fontStyle = FontStyles.Bold;
        qt.panelFeedback = pf;
        qt.textFeedback = fb;
        pf.SetActive(false);

        var btnSig = UIFactory.Btn(pq,"Boton_QuizSiguiente","Siguiente  >",
            new Vector2(320,-305),new Vector2(240,60),new Color(0.2f,0.5f,0.9f));
        btnSig.onClick.AddListener(() => { if (QuizTeorico.Instance != null) QuizTeorico.Instance.Siguiente(); });
        qt.botonSiguiente = btnSig;
        btnSig.gameObject.SetActive(false);

        pq.SetActive(false);
        qt.panelQuiz = pq;

        GameObject pr = UIFactory.Pnl(cvs,"Panel_QuizResultado",
            new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),
            Vector2.zero,new Vector2(680,460),
            new Color(0.04f,0.07f,0.14f,0.98f));
        var res = Mk(pr,"Text_QuizResultado","",30,new Vector2(0,60),new Vector2(620,300));
        res.alignment = TextAlignmentOptions.Center; res.lineSpacing = 7f;
        qt.textResultado = res;

        var btnRe = UIFactory.Btn(pr,"Boton_QuizReintentar","Intentar de nuevo",
            new Vector2(-115,-175),new Vector2(250,58),new Color(0.5f,0.15f,0.15f));
        btnRe.onClick.AddListener(() => { if (QuizTeorico.Instance != null) QuizTeorico.Instance.Reintentar(); });
        qt.botonReintentar = btnRe;

        var btnCerrar = UIFactory.Btn(pr,"Boton_QuizCerrar","Cerrar",
            new Vector2(115,-175),new Vector2(190,58),new Color(0.15f,0.15f,0.15f));
        btnCerrar.onClick.AddListener(() => { if (QuizTeorico.Instance != null) QuizTeorico.Instance.Cerrar(); });

        pr.SetActive(false);
        qt.panelResultado = pr;
    }

    static TextMeshProUGUI Mk(GameObject p, string n, string t, int fs, Vector2 pos, Vector2 size)
    {
        var tmp = UIFactory.Txt(p, n, t, fs, pos);
        tmp.rectTransform.sizeDelta = size;
        return tmp;
    }
}
