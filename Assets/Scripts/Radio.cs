using UnityEngine;

// Radio con sonido 3D: se escucha más fuerte al acercarte. E la prende o apaga.
public class Radio : Interactuable
{
    public AudioSource musica;
    public AudioSource fuenteClick;
    public AudioClip sonidoClick;

    public override string Mensaje => musica && musica.isPlaying ? "[E] Apagar radio" : "[E] Prender radio";

    public override void Interactuar()
    {
        if (!musica) return;
        if (musica.isPlaying) musica.Pause(); else musica.Play();
        if (fuenteClick && sonidoClick) fuenteClick.PlayOneShot(sonidoClick);
    }
}
