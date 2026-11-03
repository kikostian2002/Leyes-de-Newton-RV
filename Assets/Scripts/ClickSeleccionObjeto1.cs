using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-60)]
public class ClickSeleccionObjeto1 : MonoBehaviour
{
    ExperimentoController1 controller;

    void Start()
    {
        controller = FindAnyObjectByType<ExperimentoController1>();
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

        if (Physics.Raycast(ray, out RaycastHit hit, 20f))
        {
            var obj = hit.collider.GetComponent<ObjetoModulo1>();
            if (obj != null && controller != null)
                controller.SeleccionarObjeto(obj);
        }
    }
}
