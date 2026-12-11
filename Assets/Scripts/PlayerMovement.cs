using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

// Movimiento del personaje con teclado (WASD / flechas) y cámara con el mouse.
// V cambia entre tercera y primera persona. Esc libera el mouse, clic lo vuelve a bloquear.
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadCaminar = 3.5f;
    public float velocidadCorrer = 6.5f;
    public float alturaSalto = 1.2f;
    public float gravedad = -20f;

    [Header("Mouse y cámara")]
    public float sensibilidad = 0.12f;
    public Transform pivoteCamara;   // gira arriba/abajo (pitch)
    public Transform camara;         // hija del pivote
    public float distanciaTerceraPersona = 3.5f;
    public bool primeraPersona = false;
    public Renderer[] cuerpo;        // se ocultan en primera persona (solo dejan sombra)

    [Header("Pasos")]
    public AudioSource audioPasos;
    public AudioClip sonidoPaso;
    public float intervaloPaso = 0.5f;

    public bool EnMovimiento { get; private set; }
    public bool Corriendo { get; private set; }

    CharacterController cc;
    float velocidadY;
    float pitch;
    float timerPaso;
    int framesIgnorar;   // evita el salto de cámara justo al bloquear el mouse

    void Start()
    {
        cc = GetComponent<CharacterController>();
        BloquearCursor(true);
        AplicarVista();
    }

    void Update()
    {
        var kb = Keyboard.current;
        var mouse = Mouse.current;
        if (kb == null || mouse == null) return;

        // Cursor
        if (kb.escapeKey.wasPressedThisFrame) BloquearCursor(false);
        if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked) BloquearCursor(true);

        // Cambiar cámara
        if (kb.vKey.wasPressedThisFrame) { primeraPersona = !primeraPersona; AplicarVista(); }

        // Mouse: girar personaje (yaw) y cámara (pitch)
        if (framesIgnorar > 0) { framesIgnorar--; mouse.delta.ReadValue(); }
        else if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 delta = mouse.delta.ReadValue() * sensibilidad;
            transform.Rotate(0f, delta.x, 0f);
            pitch = Mathf.Clamp(pitch - delta.y, -70f, 80f);
            if (pivoteCamara) pivoteCamara.localEulerAngles = new Vector3(pitch, 0f, 0f);
        }

        // Teclado: dirección
        Vector2 entrada = Vector2.zero;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) entrada.y += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) entrada.y -= 1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) entrada.x += 1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) entrada.x -= 1f;
        entrada = Vector2.ClampMagnitude(entrada, 1f);

        Corriendo = kb.leftShiftKey.isPressed && entrada.y > 0f;
        float velocidad = Corriendo ? velocidadCorrer : velocidadCaminar;
        Vector3 movimiento = (transform.forward * entrada.y + transform.right * entrada.x) * velocidad;

        // Salto y gravedad
        if (cc.isGrounded)
        {
            if (velocidadY < 0f) velocidadY = -2f;
            if (kb.spaceKey.wasPressedThisFrame) velocidadY = Mathf.Sqrt(alturaSalto * -2f * gravedad);
        }
        velocidadY += gravedad * Time.deltaTime;
        movimiento.y = velocidadY;
        cc.Move(movimiento * Time.deltaTime);

        EnMovimiento = cc.isGrounded && entrada.sqrMagnitude > 0.01f;

        // Sonido de pasos
        if (EnMovimiento && audioPasos && sonidoPaso)
        {
            timerPaso -= Time.deltaTime * (Corriendo ? 1.7f : 1f);
            if (timerPaso <= 0f)
            {
                audioPasos.pitch = Random.Range(0.9f, 1.1f);
                audioPasos.PlayOneShot(sonidoPaso);
                timerPaso = intervaloPaso;
            }
        }
        else timerPaso = 0.1f;
    }

    // En tercera persona la cámara se acerca si choca con una pared
    void LateUpdate()
    {
        if (primeraPersona || camara == null || pivoteCamara == null) return;
        float distancia = distanciaTerceraPersona;
        if (Physics.SphereCast(pivoteCamara.position, 0.2f, -pivoteCamara.forward, out RaycastHit hit,
                               distanciaTerceraPersona, ~0, QueryTriggerInteraction.Ignore))
            distancia = Mathf.Max(0.3f, hit.distance);
        camara.localPosition = new Vector3(0f, 0f, -distancia);
    }

    void AplicarVista()
    {
        if (camara) camara.localPosition = primeraPersona ? new Vector3(0f, 0f, 0.15f)
                                                          : new Vector3(0f, 0f, -distanciaTerceraPersona);
        if (cuerpo == null) return;
        foreach (var r in cuerpo)
            if (r) r.shadowCastingMode = primeraPersona ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
    }

    void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
        if (bloquear) framesIgnorar = 3;
    }
}
