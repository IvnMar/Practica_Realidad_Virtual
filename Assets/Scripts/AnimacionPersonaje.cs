using UnityEngine;

// Animación por código: balancea brazos y piernas cuando el personaje camina.
public class AnimacionPersonaje : MonoBehaviour
{
    public PlayerMovement movimiento;
    public Transform piernaIzq, piernaDer, brazoIzq, brazoDer;
    public float amplitud = 35f;
    public float rapidez = 9f;

    float angulo;

    void Update()
    {
        float objetivo = 0f;
        if (movimiento && movimiento.EnMovimiento)
        {
            float vel = movimiento.Corriendo ? rapidez * 1.6f : rapidez;
            objetivo = Mathf.Sin(Time.time * vel) * amplitud;
        }
        angulo = Mathf.Lerp(angulo, objetivo, 12f * Time.deltaTime);

        if (piernaIzq) piernaIzq.localRotation = Quaternion.Euler(angulo, 0f, 0f);
        if (piernaDer) piernaDer.localRotation = Quaternion.Euler(-angulo, 0f, 0f);
        if (brazoIzq) brazoIzq.localRotation = Quaternion.Euler(-angulo, 0f, 0f);
        if (brazoDer) brazoDer.localRotation = Quaternion.Euler(angulo, 0f, 0f);
    }
}
