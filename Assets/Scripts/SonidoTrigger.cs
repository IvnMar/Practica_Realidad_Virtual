using UnityEngine;

// Zona invisible (collider con Is Trigger): cuando el jugador entra, suena un clip.
[RequireComponent(typeof(Collider))]
public class SonidoTrigger : MonoBehaviour
{
    public AudioSource fuente;
    public AudioClip sonido;
    public float espera = 2f;   // segundos mínimos entre repeticiones

    float ultimo = -999f;

    void Reset() { GetComponent<Collider>().isTrigger = true; }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player")) return;
        if (Time.time - ultimo < espera) return;
        ultimo = Time.time;
        if (fuente && sonido) fuente.PlayOneShot(sonido);
    }
}
