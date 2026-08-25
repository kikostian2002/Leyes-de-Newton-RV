using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class GM3 : MonoBehaviour
{
    public static GM3 Instance { get; private set; }

    public enum Fase { Hipotesis, Exploracion, ObservacionGuiada, Reflexion, EvaluacionPractica, EvaluacionTeorica }
    public Fase faseActual = Fase.Hipotesis;

    public UI3Manager uiManager;
    public Est1_Carritos est1;
    public Est2_Astronautas est2;
    public Est3_Globo est3;

    [HideInInspector] public int respuestaHipotesis = -1;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        ConfigurarCalidad();
        if (Camera.main != null && Camera.main.GetComponent<Camara3Lab>() == null)
            Camera.main.gameObject.AddComponent<Camara3Lab>();
    }

    void ConfigurarCalidad()
    {
        bool movil = Application.isMobilePlatform;

        if (movil)
        {
            QualitySettings.antiAliasing = 2;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
            QualitySettings.globalTextureMipmapLimit = 0;
            QualitySettings.pixelLightCount = 1;
            QualitySettings.shadows = UnityEngine.ShadowQuality.HardOnly;
            QualitySettings.shadowResolution = UnityEngine.ShadowResolution.Low;
            QualitySettings.shadowDistance = 15f;
        }
        else
        {
            QualitySettings.antiAliasing = 8;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
            QualitySettings.globalTextureMipmapLimit = 0;
            QualitySettings.shadows = UnityEngine.ShadowQuality.All;
        }

        if (Camera.main != null)
        {
            var cd = Camera.main.GetUniversalAdditionalCameraData();
            if (cd != null)
            {
                if (movil)
                {
                    cd.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                    cd.renderPostProcessing = false;
                }
                else
                {
                    cd.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                    cd.antialiasingQuality = AntialiasingQuality.High;
                    cd.renderPostProcessing = true;
                }
            }
        }
    }

    void Start() { StartCoroutine(IniciarConDelay()); }

    IEnumerator IniciarConDelay()
    {
        yield return new WaitForSeconds(0.6f);
        respuestaHipotesis = -1;
        IniciarExploracion();
    }

    public void IniciarHipotesis()
    {
        faseActual = Fase.Hipotesis;
        if (uiManager != null) uiManager.MostrarHipotesis();
    }

    public void GuardarHipotesis(int opcion)
    {
        respuestaHipotesis = opcion;
        IniciarExploracion();
    }

    public void IniciarExploracion()
    {
        faseActual = Fase.Exploracion;
        if (uiManager != null) uiManager.MostrarExploracion();
    }

    public void IniciarObservacionGuiada()
    {
        faseActual = Fase.ObservacionGuiada;
        if (uiManager != null) uiManager.MostrarObservacionGuiada(respuestaHipotesis);
    }

    public void IniciarReflexion()
    {
        faseActual = Fase.Reflexion;
        if (uiManager != null) uiManager.MostrarReflexion();
    }

    public void IniciarEvaluacionPractica()
    {
        faseActual = Fase.EvaluacionPractica;
        if (uiManager != null) uiManager.MostrarEvaluacionPractica();
    }

    public void IniciarEvaluacionTeorica()
    {
        faseActual = Fase.EvaluacionTeorica;
        if (uiManager != null) uiManager.OcultarEvaluacionPractica();
        if (Quiz3Teorico.Instance != null) Quiz3Teorico.Instance.IniciarQuiz();
    }
}
