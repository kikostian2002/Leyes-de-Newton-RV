using UnityEngine;
using System.Collections;

public class Est2_Astronautas : MonoBehaviour
{
    public Rigidbody rbA;
    public Rigidbody rbB;
    public float velocidad = 2f;
    public float masaA = 70f;
    public float masaB = 70f;

    [HideInInspector] public bool activado = false;

    private Transform tA;
    private Transform tB;
    private Vector3 posInicialA;
    private Vector3 posInicialB;
    private bool posicionesGuardadas = false;

    // Limites de la mesa de astronautas: X de -2.5 a 2.5
    private const float LIMITE_IZQ = -2.3f;
    private const float LIMITE_DER = 2.3f;

    public void GuardarPosicionesIniciales()
    {
        tA = GameObject.Find("Astronauta_A")?.transform;
        tB = GameObject.Find("Astronauta_B")?.transform;
        if (tA != null) posInicialA = tA.position;
        if (tB != null) posInicialB = tB.position;
        posicionesGuardadas = true;
    }

    public void Activar()
    {
        if (activado || !posicionesGuardadas) return;
        activado = true;
        StartCoroutine(Empujar());
    }

    IEnumerator Empujar()
    {
        // Acercar primero
        float dur = 0.3f;
        Vector3 pA0 = tA != null ? tA.position : Vector3.zero;
        Vector3 pB0 = tB != null ? tB.position : Vector3.zero;
        for (float t=0; t<dur; t+=Time.deltaTime)
        {
            float f = t/dur;
            if (tA != null) tA.position = Vector3.Lerp(pA0, pA0+Vector3.right*0.15f, f);
            if (tB != null) tB.position = Vector3.Lerp(pB0, pB0+Vector3.left*0.15f, f);
            yield return null;
        }
        yield return new WaitForSeconds(0.15f);

        // Separar hasta el limite de la mesa
        while (true)
        {
            bool aMoviendo = tA != null && tA.position.x > LIMITE_IZQ;
            bool bMoviendo = tB != null && tB.position.x < LIMITE_DER;
            if (!aMoviendo && !bMoviendo) break;

            float dt = Time.deltaTime;
            if (aMoviendo && tA != null)
                tA.position += Vector3.left * velocidad * dt;
            if (bMoviendo && tB != null)
                tB.position += Vector3.right * velocidad * dt;

            yield return null;
        }

        if (UI3Manager.Instance != null) UI3Manager.Instance.MostrarResultadoEst2(velocidad * masaA);
    }

    public void Reiniciar()
    {
        if (!posicionesGuardadas) return;
        StopAllCoroutines();
        activado = false;
        if (tA != null) { tA.position = posInicialA; tA.rotation = Quaternion.Euler(0,90,0); }
        if (tB != null) { tB.position = posInicialB; tB.rotation = Quaternion.Euler(0,-90,0); }
    }
}
