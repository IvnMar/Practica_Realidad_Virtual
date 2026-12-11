using UnityEngine;

// Interruptor de pared: con E prende o apaga las luces del cuarto y el foco brilla o no.
public class Interruptor : Interactuable
{
    public string nombreCuarto = "la sala";
    public Light[] luces;
    public Renderer[] focos;               // material emisivo del foco
    public Color colorFoco = new Color(1f, 0.85f, 0.6f);
    public float brilloFoco = 3f;
    public bool encendido = true;
    public AudioSource fuente;
    public AudioClip sonidoClick;

    void Start() { Aplicar(); }

    public override string Mensaje => (encendido ? "[E] Apagar luz de " : "[E] Prender luz de ") + nombreCuarto;

    public override void Interactuar()
    {
        encendido = !encendido;
        Aplicar();
        if (fuente && sonidoClick) fuente.PlayOneShot(sonidoClick);
    }

    void Aplicar()
    {
        foreach (var l in luces) if (l) l.enabled = encendido;
        foreach (var r in focos)
        {
            if (!r) continue;
            var m = r.material;   // instancia propia para no modificar el asset
            m.EnableKeyword("_EMISSION");
            m.SetColor("_EmissionColor", encendido ? colorFoco * brilloFoco : Color.black);
        }
    }
}
