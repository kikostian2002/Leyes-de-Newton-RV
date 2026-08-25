using UnityEngine;
using UnityEngine.InputSystem;

public class CamaraModulo1 : MonoBehaviour
{
    public float velocidadMovimiento = 5f;
    public float sensibilidadMouse = 0.15f;

    private float rotX = 0f;
    private float rotY = 0f;

    void Start()
    {
        rotX = transform.eulerAngles.x;
        if (rotX > 180f) rotX -= 360f;
        rotY = transform.eulerAngles.y;

        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;
        if (vrActivo)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UnityEngine.XR.InputTracking.Recenter();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;

        if (Keyboard.current == null || Mouse.current == null)
            return;

        if (!vrActivo && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        if (!vrActivo && Cursor.lockState == CursorLockMode.Locked)
        {
            var delta = Mouse.current.delta.ReadValue();
            rotY += delta.x * sensibilidadMouse;
            rotX -= delta.y * sensibilidadMouse;
            rotX = Mathf.Clamp(rotX, -80f, 80f);
            transform.rotation = Quaternion.Euler(rotX, rotY, 0f);
        }

        Vector3 dir = Vector3.zero;
        if (Keyboard.current.wKey.isPressed) dir += transform.forward;
        if (Keyboard.current.sKey.isPressed) dir -= transform.forward;
        if (Keyboard.current.aKey.isPressed) dir -= transform.right;
        if (Keyboard.current.dKey.isPressed) dir += transform.right;
        if (Keyboard.current.eKey.isPressed) dir += Vector3.up;
        if (Keyboard.current.qKey.isPressed) dir -= Vector3.up;

        if (dir != Vector3.zero)
            transform.position += dir.normalized * velocidadMovimiento * Time.deltaTime;
    }
}
