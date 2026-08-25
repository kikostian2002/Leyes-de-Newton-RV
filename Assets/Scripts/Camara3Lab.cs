using UnityEngine;
using UnityEngine.InputSystem;

public class Camara3Lab : MonoBehaviour
{
    public float velocidad = 5f;
    public float sensibilidad = 0.15f;

    private float rotX = 0f;
    private float rotY = 0f;
    private bool modoFPS = true;

    void Start()
    {
        rotX = transform.eulerAngles.x;
        if (rotX > 180f) rotX -= 360f;
        rotY = transform.eulerAngles.y;

        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;
        if (vrActivo)
        {
            modoFPS = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            UnityEngine.XR.InputTracking.Recenter();
        }
        else
        {
            SetModoFPS(true);
        }
    }

    void SetModoFPS(bool fps)
    {
        modoFPS = fps;
        Cursor.lockState = fps ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !fps;
    }

    void Update()
    {
        bool vrActivo = UnityEngine.XR.XRSettings.enabled && UnityEngine.XR.XRSettings.isDeviceActive;

        if (Keyboard.current == null || Mouse.current == null) return;

        if (!vrActivo && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetModoFPS(!modoFPS);

        if (!vrActivo && modoFPS)
        {
            var delta = Mouse.current.delta.ReadValue();
            rotY += delta.x * sensibilidad;
            rotX -= delta.y * sensibilidad;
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
            transform.position += dir.normalized * velocidad * Time.deltaTime;
    }
}
