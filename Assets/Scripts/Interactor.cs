using UnityEngine;
using UnityEngine.InputSystem;

// Va en el jugador: busca el objeto interactuable más cercano y lo usa con E.
// También dibuja la ayuda de controles en pantalla (H la oculta).
public class Interactor : MonoBehaviour
{
    public float radio = 2.2f;
    public bool mostrarAyuda = true;

    Interactuable actual;
    GUIStyle estiloMensaje, estiloAyuda;

    void Update()
    {
        actual = null;
        float mejor = radio;
        Vector3 origen = transform.position + Vector3.up * 1.2f;
        foreach (var i in Interactuable.Todos)
        {
            float d = Vector3.Distance(origen, i.Punto);
            if (d < mejor) { mejor = d; actual = i; }
        }

        var kb = Keyboard.current;
        if (kb == null) return;
        if (actual != null && kb.eKey.wasPressedThisFrame) actual.Interactuar();
        if (kb.hKey.wasPressedThisFrame) mostrarAyuda = !mostrarAyuda;
    }

    void OnGUI()
    {
        if (estiloMensaje == null)
        {
            estiloMensaje = new GUIStyle(GUI.skin.label) { fontSize = 26, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold };
            estiloMensaje.normal.textColor = Color.white;
            estiloAyuda = new GUIStyle(GUI.skin.box) { fontSize = 16, alignment = TextAnchor.UpperLeft, padding = new RectOffset(12, 12, 10, 10) };
            estiloAyuda.normal.textColor = Color.white;
        }

        if (actual != null)
            GUI.Label(new Rect(0, Screen.height * 0.75f, Screen.width, 40), actual.Mensaje, estiloMensaje);

        if (mostrarAyuda)
            GUI.Box(new Rect(15, 15, 330, 215),
                "Controles\n" +
                "WASD / flechas: moverse\n" +
                "Shift: correr     Espacio: saltar\n" +
                "Mouse: mirar\n" +
                "E: interactuar\n" +
                "V: primera / tercera persona\n" +
                "N: día / noche\n" +
                "Esc: soltar mouse (clic para volver)\n" +
                "H: ocultar esta ayuda", estiloAyuda);
    }
}
