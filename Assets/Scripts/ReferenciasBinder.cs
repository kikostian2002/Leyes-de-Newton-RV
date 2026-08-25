using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

[DefaultExecutionOrder(-200)]
public class ReferenciasBinder : MonoBehaviour
{
    void Awake()
    {
        SetMasa("Bloque_1kg", 1f);
        SetMasa("Bloque_3kg", 3f);
        SetMasa("Bloque_5kg", 5f);

        GameObject vf = GameObject.Find("VectorFuerza");
        if (vf != null)
        {
            var vfc = vf.GetComponent<VectorFuerzaController>() ?? vf.AddComponent<VectorFuerzaController>();
            vfc.cuerpo = GameObject.Find("VectorCuerpo")?.transform;
            vfc.punta  = GameObject.Find("VectorPunta")?.transform;
            if (vfc.cuerpo != null) vfc.cuerpo.gameObject.SetActive(false);
            if (vfc.punta  != null) vfc.punta.gameObject.SetActive(false);
        }
    }

    void Start() { StartCoroutine(Bind()); }

    IEnumerator Bind()
    {
        yield return new WaitForSeconds(0.15f);
        GameObject cvs = null;
        for (int i = 0; i < 30 && cvs == null; i++)
        {
            yield return new WaitForSeconds(0.05f);
            cvs = GameObject.Find("Canvas_UI");
        }
        if (cvs == null) { Debug.LogError("Canvas_UI no encontrado"); yield break; }

        UIManager ui = GetComponent<UIManager>() ?? gameObject.AddComponent<UIManager>();
        ui.textFuerza          = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Fuerza");
        ui.textMasa            = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Masa");
        ui.textAceleracion     = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Aceleracion");
        ui.textVelocidad       = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Velocidad");
        ui.textDistancia       = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Distancia");
        ui.panelFase           = UIFactory.DeepGO(cvs, "Panel_Fase");
        ui.textTituloFase      = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_TituloFase");
        ui.textDescripcionFase = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_DescFase");
        ui.botonAvanzar        = UIFactory.Deep<Button>(cvs, "Boton_Avanzar");
        ui.botonYaExplore      = UIFactory.Deep<Button>(cvs, "Boton_YaExplore_Panel");
        ui.panelObservacion    = UIFactory.DeepGO(cvs, "Panel_Observacion");
        ui.textObservacion     = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Observacion");
        ui.panelReflexion      = UIFactory.DeepGO(cvs, "Panel_Reflexion");
        ui.textReflexion       = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Reflexion");
        ui.panelEvaluacion     = UIFactory.DeepGO(cvs, "Panel_Evaluacion");
        ui.textDesafio         = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Desafio");
        ui.textFeedback        = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_Feedback");

        Button btnRef = UIFactory.Deep<Button>(cvs, "Boton_RefContinuar");
        if (btnRef != null)
        {
            btnRef.onClick.RemoveAllListeners();
            btnRef.onClick.AddListener(ui.OnBotonReflexionContinuar);
        }

        ExperimentoController exp = GetComponent<ExperimentoController>();
        if (exp != null)
        {
            exp.uiManager     = ui;
            exp.barraFuerza   = UIFactory.Deep<Slider>(cvs, "Slider_Fuerza");
            exp.textFuerzaNum = UIFactory.Deep<TextMeshProUGUI>(cvs, "Text_FuerzaNum");
            exp.bloque1kg     = GameObject.Find("Bloque_1kg")?.GetComponent<BloqueController>();
            exp.bloque3kg     = GameObject.Find("Bloque_3kg")?.GetComponent<BloqueController>();
            exp.bloque5kg     = GameObject.Find("Bloque_5kg")?.GetComponent<BloqueController>();
            GameObject vf = GameObject.Find("VectorFuerza");
            if (vf != null) exp.vectorFuerza = vf.GetComponent<VectorFuerzaController>();
        }

        GameManager gm = GetComponent<GameManager>();
        if (gm != null) { gm.uiManager = ui; gm.experimentoController = exp; }

        EvaluacionController ev = GetComponent<EvaluacionController>();
        if (ev != null) { ev.uiManager = ui; ev.experimentoController = exp; }

        Debug.Log("ReferenciasBinder OK");
        Destroy(this);
    }

    void SetMasa(string nombre, float masa)
    {
        var go = GameObject.Find(nombre);
        if (go == null) return;
        var bc = go.GetComponent<BloqueController>();
        if (bc != null) bc.masa = masa;
        var rb = go.GetComponent<Rigidbody>();
        if (rb != null) rb.mass = masa;
    }
}
