using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public static class CanvasBuilderTeoria
{
    public static void Build(GameObject cvs)
    {
        var pr = UIFactory.Pnl(cvs,"Panel_Reflexion",
            new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),
            Vector2.zero,new Vector2(1250,820),new Color(0.07f,0.04f,0.16f,0.97f));

        var tit = CanvasBuilder.MkTxt(pr,"Text_RefTitle","SEGUNDA LEY DE NEWTON",
            38,new Vector2(0,353),new Vector2(1150,50));
        tit.fontStyle = FontStyles.Bold;
        tit.color = new Color(0.8f,0.5f,1f);
        tit.alignment = TextAlignmentOptions.Center;

        var videoGO = new GameObject("VideoPanel");
        videoGO.transform.SetParent(pr.transform,false);
        RawImage rawImg = videoGO.AddComponent<RawImage>();
        RectTransform vrt = videoGO.GetComponent<RectTransform>();
        vrt.anchorMin = new Vector2(0.5f,0.5f); vrt.anchorMax = new Vector2(0.5f,0.5f);
        vrt.pivot = new Vector2(0.5f,0.5f);
        vrt.anchoredPosition = new Vector2(-330,-20);
        vrt.sizeDelta = new Vector2(560,380);

        VideoPlayer vp = Object.FindAnyObjectByType<VideoPlayer>();
        if (vp != null && vp.targetTexture != null)
            rawImg.texture = vp.targetTexture;
        else
            rawImg.color = new Color(0.05f,0.05f,0.08f);

        // Agrandado de nuevo (era 24, luego se pisaba con 33) con bastante
        // margen extra esta vez: panel y contenedor mas altos.
        var ref2 = CanvasBuilder.MkTxt(pr,"Text_Reflexion","",
            28,new Vector2(310,-20),new Vector2(560,620));
        ref2.alignment = TextAlignmentOptions.TopLeft;
        ref2.lineSpacing = 3f;

        UIFactory.Btn(pr,"Boton_RefContinuar","Ir al Quiz  ->",
            new Vector2(0,-370),new Vector2(320,64),new Color(0.45f,0.15f,0.75f));

        pr.SetActive(false);
    }
}
