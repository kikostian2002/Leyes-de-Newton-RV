using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;

public class BotonVolverMenu : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(CrearBoton());
    }

    System.Collections.IEnumerator CrearBoton()
    {
        yield return new WaitForSeconds(0.8f);

        // Buscar canvas existente o crear uno nuevo
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) yield break;
        GameObject cvs = canvas.gameObject;

        // Boton volver - esquina superior derecha
        GameObject btnGO = new GameObject("Boton_VolverMenu");
        btnGO.transform.SetParent(cvs.transform, false);
        btnGO.AddComponent<Image>().color = new Color(0.15f, 0.15f, 0.2f, 0.9f);
        var btn = btnGO.AddComponent<Button>();
        var col = btn.colors;
        col.highlightedColor = new Color(0.3f, 0.3f, 0.4f);
        btn.colors = col;
        var rt = btnGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1, 1);
        rt.anchorMax = new Vector2(1, 1);
        rt.pivot = new Vector2(1, 1);
        rt.anchoredPosition = new Vector2(-15, -15);
        rt.sizeDelta = new Vector2(200, 50);

        // Texto del boton
        GameObject txtGO = new GameObject("Txt");
        txtGO.transform.SetParent(btnGO.transform, false);
        var tmp = txtGO.AddComponent<TextMeshProUGUI>();
        tmp.text = "Menu principal";
        tmp.fontSize = 16;
        tmp.color = Color.white;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        var trt = txtGO.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = Vector2.zero;
        trt.offsetMax = Vector2.zero;

        btn.onClick.AddListener(() => SceneManager.LoadScene("MenuPrincipal"));
    }
}
