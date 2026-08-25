using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum Fase { Exploracion, Teoria, Quiz, QuizTeorico }
    public Fase faseActual = Fase.Exploracion;

    public UIManager uiManager;
    public ExperimentoController experimentoController;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        ConfigurarCalidad();
        if (Camera.main != null && Camera.main.GetComponent<CamaraLaboratorio>() == null)
            Camera.main.gameObject.AddComponent<CamaraLaboratorio>();
    }

    void ConfigurarCalidad()
    {
        bool movil = Application.isMobilePlatform;

        if (movil)
        {
            // Perfil liviano para Android/VR Box (Adreno 730)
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
            // Perfil de escritorio/Editor (sin cambios respecto al original)
            QualitySettings.antiAliasing = 8;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
            QualitySettings.globalTextureMipmapLimit = 0;
            QualitySettings.pixelLightCount = 4;
            QualitySettings.shadows = UnityEngine.ShadowQuality.All;
        }

        if (Camera.main != null)
        {
            var camData = Camera.main.GetUniversalAdditionalCameraData();
            if (camData != null)
            {
                if (movil)
                {
                    // MSAA/SMAA cuestan mucho en estereo (se renderiza 2 veces por frame).
                    // FXAA es mucho mas barato y alcanza para VR movil.
                    camData.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                    camData.renderPostProcessing = false;
                }
                else
                {
                    camData.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
                    camData.antialiasingQuality = AntialiasingQuality.High;
                    camData.renderPostProcessing = true;
                }
            }
        }
    }

    void Start() { StartCoroutine(IniciarConDelay()); }

    IEnumerator IniciarConDelay()
    {
        yield return new WaitForSeconds(0.6f);
        IniciarExploracion();
    }

    public void IniciarExploracion()
    {
        faseActual = Fase.Exploracion;
        if (experimentoController != null)
        {
            experimentoController.HabilitarInteraccion(true);
            experimentoController.SeleccionarBloque(1);
        }
        if (uiManager != null) uiManager.MostrarExploracion();
    }

    public void TerminarExploracion() { IniciarTeoria(); }

    public void IniciarTeoria()
    {
        faseActual = Fase.Teoria;
        if (experimentoController != null) experimentoController.HabilitarInteraccion(false);
        if (uiManager != null) uiManager.MostrarTeoria();
    }

    public void IniciarQuiz()
    {
        faseActual = Fase.Quiz;
        if (experimentoController != null)
        {
            experimentoController.ReiniciarBloques();
            experimentoController.HabilitarInteraccion(true);
            experimentoController.SeleccionarBloque(1);
        }
        if (uiManager != null) uiManager.MostrarQuiz();
    }

    // Llamado desde el panel de desafios practicos al terminarlos
    public void IniciarQuizTeorico()
    {
        faseActual = Fase.QuizTeorico;
        if (experimentoController != null) experimentoController.HabilitarInteraccion(false);
        if (uiManager != null) uiManager.OcultarQuiz();
        // Bloquear cursor para ver los paneles
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        if (QuizTeorico.Instance != null) QuizTeorico.Instance.IniciarQuiz();
    }
}
