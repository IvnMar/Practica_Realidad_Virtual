using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

// Cambia entre día y noche con la tecla N: sol, luz ambiental, cielo y luces exteriores.
public class DiaNoche : MonoBehaviour
{
    public Light sol;
    public Light[] lucesDeNoche;       // por ejemplo el foco del porche
    public bool esDeDia = true;
    public Color ambienteDia = new Color(0.55f, 0.6f, 0.7f);
    public Color ambienteNoche = new Color(0.04f, 0.05f, 0.1f);
    public Color cieloNoche = new Color(0.02f, 0.03f, 0.08f);

    void Start() { Aplicar(); }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.nKey.wasPressedThisFrame) { esDeDia = !esDeDia; Aplicar(); }
    }

    void Aplicar()
    {
        if (sol)
        {
            sol.intensity = esDeDia ? 1.3f : 0.08f;
            sol.color = esDeDia ? new Color(1f, 0.95f, 0.85f) : new Color(0.5f, 0.6f, 1f);
        }

        Color amb = esDeDia ? ambienteDia : ambienteNoche;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = amb;
        var sh = new SphericalHarmonicsL2();
        sh.AddAmbientLight(amb);
        RenderSettings.ambientProbe = sh;

        if (lucesDeNoche != null)
            foreach (var l in lucesDeNoche) if (l) l.enabled = !esDeDia;

        var cam = Camera.main;
        if (cam)
        {
            cam.clearFlags = esDeDia ? CameraClearFlags.Skybox : CameraClearFlags.SolidColor;
            cam.backgroundColor = cieloNoche;
        }
    }
}
