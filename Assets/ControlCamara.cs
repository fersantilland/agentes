using UnityEngine;
using UnityEngine.InputSystem;

// Controles de cámara para la vista Game. Se agrega sola a la Main Camera al darle Play.
//   WASD / flechas : mover          Rueda del mouse : acercar / alejar
//   Shift          : más rápido     C               : cambiar vista desde arriba / 3D
//   R              : vista inicial
//   En 3D: clic derecho + arrastrar para girar, Q / E para bajar / subir.
public class ControlCamara : MonoBehaviour
{
    public float velocidad = 60f;
    public float sensibilidadMouse = 0.2f;

    Camera cam;
    bool vista3D;
    float yaw, pitch = 45;
    Vector3 posicionInicial;
    Quaternion rotacionInicial;
    float tamanoInicial;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AgregarALaCamara()
    {
        Camera principal = Camera.main;
        if (principal != null && principal.GetComponent<ControlCamara>() == null)
            principal.gameObject.AddComponent<ControlCamara>();
    }

    void Start()
    {
        cam = GetComponent<Camera>();
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
        tamanoInicial = cam.orthographicSize;
    }

    void Update()
    {
        Keyboard teclado = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (teclado == null) return;

        if (teclado.cKey.wasPressedThisFrame) CambiarVista();
        if (teclado.rKey.wasPressedThisFrame) VistaInicial();

        Vector2 mover = Vector2.zero;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) mover.y += 1;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) mover.y -= 1;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) mover.x += 1;
        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) mover.x -= 1;

        float rapidez = velocidad * (teclado.leftShiftKey.isPressed ? 3 : 1) * Time.deltaTime;
        float rueda = mouse != null ? mouse.scroll.ReadValue().y : 0;

        if (!vista3D)
        {
            // Vista desde arriba: mover sobre el mapa y hacer zoom.
            rapidez *= cam.orthographicSize / 60f;
            transform.position += new Vector3(mover.x, 0, mover.y) * rapidez;
            if (rueda != 0)
                cam.orthographicSize = Mathf.Clamp(cam.orthographicSize * (rueda > 0 ? 0.9f : 1.1f), 8, 200);
        }
        else
        {
            // Vista 3D: girar con clic derecho y moverse como en el editor.
            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue();
                yaw += delta.x * sensibilidadMouse;
                pitch = Mathf.Clamp(pitch - delta.y * sensibilidadMouse, 5, 89);
            }
            transform.rotation = Quaternion.Euler(pitch, yaw, 0);

            Quaternion giro = Quaternion.Euler(0, yaw, 0);
            Vector3 movimiento = giro * new Vector3(mover.x, 0, mover.y) * rapidez;
            if (teclado.eKey.isPressed) movimiento.y += rapidez;
            if (teclado.qKey.isPressed) movimiento.y -= rapidez;
            if (rueda != 0) movimiento += transform.forward * (rueda > 0 ? 8 : -8);

            Vector3 nueva = transform.position + movimiento;
            nueva.y = Mathf.Max(nueva.y, 2);
            transform.position = nueva;
        }
    }

    void CambiarVista()
    {
        Vector3 centro = PuntoEnElSuelo();
        vista3D = !vista3D;

        if (vista3D)
        {
            cam.orthographic = false;
            yaw = 0;
            pitch = 45;
            transform.rotation = Quaternion.Euler(pitch, yaw, 0);
            transform.position = centro - transform.forward * 60;
        }
        else
        {
            cam.orthographic = true;
            transform.rotation = rotacionInicial;
            transform.position = new Vector3(centro.x, posicionInicial.y, centro.z);
        }
    }

    void VistaInicial()
    {
        vista3D = false;
        cam.orthographic = true;
        cam.orthographicSize = tamanoInicial;
        transform.SetPositionAndRotation(posicionInicial, rotacionInicial);
    }

    // El punto del suelo (y = 0) que está en el centro de la pantalla.
    Vector3 PuntoEnElSuelo()
    {
        Vector3 adelante = transform.forward;
        if (adelante.y > -0.01f) return new Vector3(transform.position.x, 0, transform.position.z);
        float distancia = -transform.position.y / adelante.y;
        return transform.position + adelante * distancia;
    }
}
