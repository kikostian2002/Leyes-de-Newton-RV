using UnityEngine;

public class VectorFuerzaController : MonoBehaviour
{
    public Transform cuerpo;
    public Transform punta;

    private BloqueController bloqueActivo;
    private float fuerzaNorm = 0f;

    void Update()
    {
        if (bloqueActivo == null || fuerzaNorm <= 0.01f)
        {
            if (cuerpo != null) cuerpo.gameObject.SetActive(false);
            if (punta != null)  punta.gameObject.SetActive(false);
            return;
        }

        // Posicion: encima del bloque seleccionado
        Vector3 base3 = bloqueActivo.transform.position + Vector3.up * 0.8f;
        float largo = Mathf.Lerp(0.1f, 2.0f, fuerzaNorm);

        // Cuerpo (cilindro): escala en Y = largo, apunta en -Z
        if (cuerpo != null)
        {
            cuerpo.gameObject.SetActive(true);
            cuerpo.position = base3 + Vector3.back * (largo * 0.5f);
            cuerpo.rotation = Quaternion.Euler(90f, 0f, 0f);
            cuerpo.localScale = new Vector3(0.1f, largo * 0.5f, 0.1f);
        }

        // Punta (esfera): al final del cuerpo
        if (punta != null)
        {
            punta.gameObject.SetActive(true);
            float esc = Mathf.Lerp(0.15f, 0.35f, fuerzaNorm);
            punta.position = base3 + Vector3.back * (largo + 0.1f);
            punta.localScale = new Vector3(esc, esc, esc);
        }
    }

    public void SetBloque(BloqueController bloque)
    {
        bloqueActivo = bloque;
    }

    public void SetFuerza(float normalizada)
    {
        fuerzaNorm = normalizada;
    }
}
