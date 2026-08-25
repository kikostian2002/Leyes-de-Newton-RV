using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public static class CanvasBuilderTeoria
{
    public static void Build(GameObject cvs)
    {
        GameObject pr = UIFactory.Pnl(cvs,"Panel_Reflexion",
            new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),
            Vector2.zero,new Vector2(1250,720),new Color(0.07f,0.04f,0.16f,0.97f));

        var tit = CanvasBuilder.MkTxt(pr,"Text_RefTitle","SEGUNDA LEY DE NEWTON",
            38,new Vector2(0,328),new Vector2(1150,50));
        tit.fontStyle = FontStyles.Bold;
        tit.color = new Color(0.8f,0.5f,1f);
        tit.alignment = TextAlignmentOptions.Center;

        GameObject videoGO = new GameObject("VideoPanel");
        videoGO.transform.SetParent(pr.transform,false);
        RawImage rawImg = videoGO.AddComponent<RawImage>();
        RectTransform vrt = videoGO.GetComponent<RectTransform>();
        vrt.anchorMin = new Vector2(0.5f,0.5f); vrt.anchorMax = new Vector2(0.5f,0.5f);
        vrt.pivot = new Vector2(0.5f,0.5f);
        vrt.anchoredPosition = new Vector2(-330,15);
        vrt.sizeDelta = new Vector2(560,320);

        VideoPlayer vp = Object.FindAnyObjectByType<VideoPlayer>();
        if (vp != null && vp.targetTexture != null)
            rawImg.texture = vp.targetTexture;
        else
            rawImg.color = new Color(0.05f,0.05f,0.08f);

        // Bajado de 33 a 24 - el texto desbordaba el contenedor y se pisaba
        // con el boton "Ir al Quiz". Con esto entra completo.
        var ref2 = CanvasBuilder.MkTxt(pr,"Text_Reflexion","",
            24,new Vector2(310,15),new Vector2(560,520));
        ref2.alignment = TextAlignmentOptions.TopLeft;
        ref2.lineSpacing = 3f;

        UIFactory.Btn(pr,"Boton_RefContinuar","Ir al Quiz  ->",
            new Vector2(0,-322),new Vector2(320,64),new Color(0.45f,0.15f,0.75f));

        pr.SetActive(false);
    }
}
