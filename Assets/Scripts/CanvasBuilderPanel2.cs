using UnityEngine;
using UnityEngine.UI;
using TMPro;

public partial class CanvasBuilder : MonoBehaviour
{
    void BuildPanelBienvenida(GameObject cvs)
    {
        var pf = UIFactory.Pnl(cvs,"Panel_Fase",new Vector2(0.5f,0.5f),new Vector2(0.5f,0.5f),new Vector2(0,40),new Vector2(780,600),new Color(0.04f,0.07f,0.14f,0.97f));
        var tit = MkTxt(pf,"Text_TituloFase","TITULO",42,new Vector2(0,255),new Vector2(740,48));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(0.4f,0.9f,1f); tit.alignment = TextAlignmentOptions.Center;
        var desc = MkTxt(pf,"Text_DescFase","",30,new Vector2(0,25),new Vector2(730,360));
        desc.alignment = TextAlignmentOptions.TopLeft;
        desc.lineSpacing = 3f;
        UIFactory.Btn(pf,"Boton_Avanzar","Entendido, explorar",new Vector2(0,-260),new Vector2(340,64),new Color(0.2f,0.55f,1f));
        pf.SetActive(false);
    }

    void BuildPanelObservacion(GameObject cvs)
    {
        // Movido a la esquina inferior izquierda - antes chocaba con
        // Panel_Evaluacion (Desafios), que puede aparecer al mismo tiempo
        // ya que este panel de resultado se muestra cada vez que empujas
        // un bloque, sea cual sea la fase.
        var po = UIFactory.Pnl(cvs,"Panel_Observacion",new Vector2(0,0),new Vector2(0,0),new Vector2(220,215),new Vector2(410,230),new Color(0.04f,0.14f,0.04f,0.93f));
        var to = MkTxt(po,"Text_Observacion","",28,Vector2.zero,new Vector2(380,210));
        to.alignment = TextAlignmentOptions.TopLeft; po.SetActive(false);
    }

    void BuildPanelQuiz(GameObject cvs)
    {
        var pe = UIFactory.Pnl(cvs,"Panel_Evaluacion",new Vector2(1,0.5f),new Vector2(1,0.5f),new Vector2(-230,0),new Vector2(450,600),new Color(0.1f,0.04f,0.04f,0.95f));
        var tit = MkTxt(pe,"Text_EvalTitle","DESAFIOS",34,new Vector2(0,260),new Vector2(425,42));
        tit.fontStyle = FontStyles.Bold; tit.color = new Color(1f,0.5f,0.15f); tit.alignment = TextAlignmentOptions.Center;

        string[] textos = {
            "1. Bloque 1 kg:\nlogra aceleracion > 30 m/s2",
            "2. Bloque 5 kg:\nlogra aceleracion < 3 m/s2",
            "3. Aplica la misma fuerza\na los 3 bloques y compara"
        };
        float[] textY = { 195f, 95f, -5f };
        float[] checkY = { 155f, 55f, -45f };
        var checks = new TextMeshProUGUI[3];
        for (int i = 0; i < 3; i++)
        {
            var linea = MkTxt(pe,"DesafioTxt"+i,textos[i],20,new Vector2(0,textY[i]),new Vector2(420,60));
            linea.alignment = TextAlignmentOptions.Center;
            var chk = MkTxt(pe,"DesafioCheck"+i,"Pendiente",19,new Vector2(0,checkY[i]),new Vector2(420,30));
            chk.fontStyle = FontStyles.Bold; chk.alignment = TextAlignmentOptions.Center;
            chk.color = new Color(1f,0.6f,0.3f);
            checks[i] = chk;
        }

        var fb = MkTxt(pe,"Text_Feedback","",18,new Vector2(0,-150),new Vector2(420,55));
        fb.color = new Color(0.3f,1f,0.4f); fb.alignment = TextAlignmentOptions.Center;
        var btnQt = UIFactory.Btn(pe,"Boton_IrQuizTeorico","Evaluacion teorica  >",new Vector2(0,-260),new Vector2(340,56),new Color(0.2f,0.3f,0.7f));
        btnQt.onClick.AddListener(() => { if(GameManager.Instance!=null) GameManager.Instance.IniciarQuizTeorico(); });

        var ui = FindAnyObjectByType<UIManager>();
        if (ui != null) ui.checksDesafios = checks;

        pe.SetActive(false);
    }
}
