using UnityEngine;
using System.Collections;

public class Est1_Carritos : MonoBehaviour
{
    public Rigidbody rbAzul;
    public Rigidbody rbRojo;
    public Transform resorte;

    public float velocidad = 3f;
    public float masaAzul = 1f;
    public float masaRojo = 3f;

    [HideInInspector] public bool activado = false;

    private Transform tAzul;
    private Transform tRojo;
    private Vector3 posInicialAzul;
    private Vector3 posInicialRojo;
    private Vector3 posInicialResorte;
    private Vector3 escalaInicialResorte;
    private bool posicionesGuardadas = false;

    // Limites de la mesa de carritos: X de -12.5 a -7.5
    private const float LIMITE_IZQ = -12.3f;
    private const float LIMITE_DER = -7.7f;

    public void GuardarPosicionesIniciales()
    {
        tAzul = GameObject.Find("Carrito_Azul")?.transform;
        tRojo = GameObject.Find("Carrito_Rojo")?.transform;
        if (tAzul != null) posInicialAzul = tAzul.position;
        if (tRojo != null) posInicialRojo = tRojo.position;
        if (resorte != null) { posInicialResorte = resorte.position; escalaInicialResorte = resorte.localScale; }
        posicionesGuardadas = true;
    }

    public void Activar()
    {
        if (activado || !posicionesGuardadas) return;
        activado = true;
        StartCoroutine(AnimarResorteYMover());
    }

    IEnumerator AnimarResorteYMover()
    {
        if (resorte != null)
        {
            Vector3 escIni = escalaInicialResorte;
            Vector3 escComp = new Vector3(escIni.x*1.8f, escIni.y*0.3f, escIni.z*1.8f);
            for (float t=0; t<0.4f; t+=Time.deltaTime)
            { resorte.localScale = Vector3.Lerp(escIni, escComp, t/0.4f); yield return null; }
            yield return new WaitForSeconds(0.1f);
            resorte.gameObject.SetActive(false);
        }

        float velAzul = velocidad / masaAzul;
        float velRojo = velocidad / masaRojo;

        while (true)
        {
            bool azulMoviendo = tAzul != null && tAzul.position.x > LIMITE_IZQ;
            bool rojoMoviendo = tRojo != null && tRojo.position.x < LIMITE_DER;

            if (!azulMoviendo && !rojoMoviendo) break;

            float dt = Time.deltaTime;
            if (azulMoviendo && tAzul != null)
                tAzul.position += Vector3.left * velAzul * dt;
            if (rojoMoviendo && tRojo != null)
                tRojo.position += Vector3.right * velRojo * dt;

            yield return null;
        }

        if (UI3Manager.Instance != null)
            UI3Manager.Instance.MostrarResultadoEst1(velocidad, masaAzul, masaRojo);
    }

    public void Reiniciar()
    {
        if (!posicionesGuardadas) return;
        StopAllCoroutines();
        activado = false;
        if (tAzul != null) { tAzul.position = posInicialAzul; tAzul.rotation = Quaternion.Euler(0,90,0); }
        if (tRojo != null) { tRojo.position = posInicialRojo; tRojo.rotation = Quaternion.Euler(0,-90,0); }
        if (resorte != null) { resorte.gameObject.SetActive(true); resorte.position = posInicialResorte; resorte.localScale = escalaInicialResorte; }
    }
}
