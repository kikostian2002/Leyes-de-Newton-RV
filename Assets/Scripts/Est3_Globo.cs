using UnityEngine;
using System.Collections;

public class Est3_Globo : MonoBehaviour
{
    public Rigidbody rbGlobo;
    public Transform boquilla;
    public float velocidadSubida = 1.2f;
    public float alturaMaxima = 3f;
    public float duracionVuelo = 3f;

    [HideInInspector] public bool activado = false;

    private Transform tGlobo;
    private Vector3 posInicial;
    private Vector3 escalaInicial;
    private bool posicionesGuardadas = false;

    public void GuardarPosicionesIniciales()
    {
        tGlobo = GameObject.Find("Globo")?.transform;
        if (tGlobo != null) { posInicial = tGlobo.position; escalaInicial = tGlobo.localScale; }
        posicionesGuardadas = true;
    }

    public void Activar()
    {
        if (activado || !posicionesGuardadas) return;
        activado = true;
        StartCoroutine(VolarGlobo());
    }

    IEnumerator VolarGlobo()
    {
        if (tGlobo == null) yield break;

        // Vibrar
        Vector3 posBase = tGlobo.position;
        for (float t=0; t<0.5f; t+=Time.deltaTime)
        {
            tGlobo.position = posBase + new Vector3(Mathf.Sin(t*40f)*0.03f, 0, 0);
            yield return null;
        }
        tGlobo.position = posBase;

        // Subir hasta altura maxima sobre la mesa y desinflar
        float yMax = posInicial.y + alturaMaxima;
        float total = 0f;

        while (total < duracionVuelo)
        {
            total += Time.deltaTime;
            float pct = total / duracionVuelo;

            if (tGlobo.position.y < yMax)
                tGlobo.position += Vector3.up * velocidadSubida * Time.deltaTime;
            else
                tGlobo.position = new Vector3(tGlobo.position.x, yMax, tGlobo.position.z);

            tGlobo.localScale = Vector3.Lerp(escalaInicial, escalaInicial * 0.3f, pct);
            yield return null;
        }

        if (UI3Manager.Instance != null) UI3Manager.Instance.MostrarResultadoEst3(velocidadSubida * 10f);
    }

    public void Reiniciar()
    {
        if (!posicionesGuardadas) return;
        StopAllCoroutines();
        activado = false;
        if (tGlobo != null) { tGlobo.position = posInicial; tGlobo.localScale = escalaInicial; }
    }
}
