using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class MenuExtra1raLey : MonoBehaviour
{
    void Start()
    {
        var cvs = GameObject.Find("Canvas_Menu");
        if (cvs == null) return;
        if (cvs.transform.Find("Btn_1raLey") != null) return;

        CrearBoton(cvs, "Btn_1raLey", "Primera Ley de Newton", "Inercia",
            "Un cuerpo en reposo o en movimiento\nsigue asi a menos que una\nfuerza neta actue sobre el.",
            new Vector2(-600, -10),
            new Color(0.4f, 0.18f, 0.5f), new Color(0.62f, 0.3f, 0.78f), "1ra_Ley");
    }

    void CrearBoton(GameObject cvs, string nombre, string titulo, string formula,
        string desc, Vector2 pos, Color cBase, Color cHover, string escena)
    {
        var go = new GameObject(nombre); go.transform.SetParent(cvs.transform, false);
        var img = go.AddComponent<Image>(); img.color = cBase;
        var btn = go.AddComponent<Button>();
        var col = btn.colors;
        col.normalColor = cBase; col.highlightedColor = cHover; col.pressedColor = cBase * 0.7f;
        btn.colors = col;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(520, 340);

        var borde = new GameObject("Borde"); borde.transform.SetParent(go.transform, false);
        borde.AddComponent<Image>().color = cHover;
        var brt = borde.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0, 1); brt.anchorMax = new Vector2(1, 1);
        brt.pivot = new Vector2(0.5f, 1); brt.offsetMin = new Vector2(0, -6); brt.offsetMax = Vector2.zero;

        TxtH(go, "Tit", titulo, 36, new Vector2(0, 110), new Vector2(490, 54), Color.white, FontStyles.Bold);
        TxtH(go, "Formula", formula, 42, new Vector2(0, 48), new Vector2(490, 58), cHover, FontStyles.Bold);
        TxtH(go, "Desc", desc, 29, new Vector2(0, -48), new Vector2(490, 115), new Color(0.9f, 0.94f, 1f), FontStyles.Bold);
        TxtH(go, "BtnTxt", "Comenzar  >", 26, new Vector2(0, -142), new Vector2(260, 46), Color.white, FontStyles.Bold);

        string sn = escena;
        btn.onClick.AddListener(() => SceneManager.LoadScene(sn));
    }

    void TxtH(GameObject p, string n, string t, int s, Vector2 pos, Vector2 sz, Color c, FontStyles fs)
    {
        var go = new GameObject(n); go.transform.SetParent(p.transform, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = t; tmp.fontSize = s; tmp.color = c; tmp.fontStyle = fs;
        tmp.alignment = TextAlignmentOptions.Center; tmp.enableWordWrapping = true;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = sz;
    }
}
