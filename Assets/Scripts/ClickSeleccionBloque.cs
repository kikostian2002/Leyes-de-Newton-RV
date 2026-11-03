using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-60)]
public class ClickSeleccionBloque : MonoBehaviour
{
    public static bool SeleccionoEsteFrame = false;

    private ExperimentoController experimentoController;

    void Start()
    {
        experimentoController = FindAnyObjectByType<ExperimentoController>();
    }

    void LateUpdate()
    {
        SeleccionoEsteFrame = false;
    }

    void Update()
    {
        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;

        bool clic = vrActivo ? VRInput.ConfirmPressed()
            : (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
        if (!clic) return;

        Ray ray = vrActivo
            ? new Ray(Camera.main.transform.position, Camera.main.transform.forward)
            : Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (!vrActivo && Cursor.lockState == CursorLockMode.Locked) return;

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            BloqueController bloque = hit.collider.GetComponent<BloqueController>();
            if (bloque != null && experimentoController != null)
            {
                if (bloque != experimentoController.BloqueSeleccionado)
                {
                    if (bloque.masa == 1f) experimentoController.SeleccionarBloque(1);
                    else if (bloque.masa == 3f) experimentoController.SeleccionarBloque(2);
                    else if (bloque.masa == 5f) experimentoController.SeleccionarBloque(3);
                }
                SeleccionoEsteFrame = true;
            }
        }
    }
}
