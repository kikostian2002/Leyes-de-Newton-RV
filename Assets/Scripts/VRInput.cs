using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

// Deteccion de "confirmar/clic" compartida entre las 3 leyes.
// Excluimos:
// - Los botones VIRTUALES arriba/abajo/izq/der que el propio joystick
//   analogo genera solo (son hijos de leftStick/rightStick) - por eso
//   inclinar el stick a fondo se sentia como un clic sin querer.
// - El D-Pad fisico si lo hubiera, y los botones de sistema
//   (start/select/power/home/menu).
public static class VRInput
{
    static readonly string[] EXCLUIDOS_POR_NOMBRE = { "dpad", "start", "select", "system", "home", "menu" };

    public static bool ConfirmPressed()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            return true;

        var gp = Gamepad.current;
        if (gp == null) return false;

        foreach (var control in gp.allControls)
        {
            if (!(control is ButtonControl bc) || !bc.wasPressedThisFrame) continue;

            // Botones virtuales que cuelgan directamente del stick
            // analogo (arriba/abajo/izq/der derivados de inclinarlo).
            if (control.parent == gp.leftStick || control.parent == gp.rightStick) continue;

            string nombre = control.name.ToLowerInvariant();
            bool excluido = false;
            foreach (var patron in EXCLUIDOS_POR_NOMBRE)
            {
                if (nombre.Contains(patron)) { excluido = true; break; }
            }
            if (excluido) continue;

            return true;
        }

        return false;
    }
}
