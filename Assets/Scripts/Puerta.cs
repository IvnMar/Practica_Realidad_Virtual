using UnityEngine;

// Va en el objeto bisagra de la puerta. Con E se abre o se cierra con sonido.
public class Puerta : Interactuable
{
    public Transform hoja;            // la parte visible de la puerta
    public float anguloAbierta = -95f;
    public Vector3 eje = Vector3.up;   // eje de giro: arriba = puerta normal, derecha = portón que sube
    public string nombre = "puerta";
    public float velocidad = 4f;
    public AudioSource fuente;
    public AudioClip sonidoAbrir;
    public AudioClip sonidoCerrar;

    bool abierta;
    Quaternion rotCerrada, rotAbierta;

    void Start()
    {
        rotCerrada = transform.localRotation;
        rotAbierta = rotCerrada * Quaternion.AngleAxis(anguloAbierta, eje);
    }

    void Update()
    {
        Quaternion objetivo = abierta ? rotAbierta : rotCerrada;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, objetivo, velocidad * Time.deltaTime);
    }

    public override Vector3 Punto => hoja ? hoja.position : transform.position;
    public override string Mensaje => (abierta ? "[E] Cerrar " : "[E] Abrir ") + nombre;

    public override void Interactuar()
    {
        abierta = !abierta;
        var clip = abierta ? sonidoAbrir : sonidoCerrar;
        if (fuente && clip) fuente.PlayOneShot(clip);
    }
}
