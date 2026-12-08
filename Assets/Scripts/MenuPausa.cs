using UnityEngine;
using UnityEngine.Events;

// Abre y cierra el menú de pausa (Canvas en World Space) con el botón Menú
// del mando izquierdo. Al abrirlo lo coloca delante del usuario, a una
// distancia cómoda de lectura (1,5-2 m), y opcionalmente congela el juego.
// Va en un GameObject vacío "MenuPausa_Gestor" (NO dentro del Canvas,
// porque el Canvas se desactiva).
public class MenuPausa : MonoBehaviour
{
    // Consultable desde otros scripts (DisparoLagrimas lo usa para no disparar).
    public static bool EstaEnPausa { get; private set; }

    [Header("Referencias")]
    [SerializeField] private GameObject menu;          // Raíz del menú (el prefab EmptyUIBackplateWithCanvas)
    [SerializeField] private Transform cabeza;         // CameraRig/TrackingSpace/CenterEyeAnchor

    [Header("Entrada")]
    [SerializeField] private OVRInput.Button botonPausa = OVRInput.Button.Start;   // Botón Menú (mando izquierdo)
    [SerializeField] private OVRInput.Controller mando = OVRInput.Controller.LTouch;
    [SerializeField] private UnityEngine.InputSystem.Key teclaEditor = UnityEngine.InputSystem.Key.Escape;                  // Atajo para probar en el editor

    [Header("Colocación")]
    [SerializeField, Range(1.5f, 2f)] private float distancia = 1.7f;
    [SerializeField] private float alturaRelativa = -0.1f;   // Ligeramente por debajo de los ojos

    [Header("Comportamiento")]
    [SerializeField] private bool congelarTiempo = true;     // Time.timeScale = 0 (para enemigos y lágrimas)
    [SerializeField] private bool seguirMirada = true;       // El menú abierto se recoloca suavemente delante de ti
    [SerializeField] private float suavizado = 4f;           // Más alto = sigue más rápido
    [SerializeField] private float anguloMuerto = 20f;       // No se mueve hasta que giras más de estos grados (evita temblores)

    [Header("Eventos (opcionales)")]
    public UnityEvent alPausar;
    public UnityEvent alReanudar;

    private void Start()
    {
        // Con el juego en pausa (Time.timeScale = 0) las animaciones normales se congelan,
        // y los toggles del UI Set no cambiarían su check hasta reanudar. Se les pone tiempo
        // sin escalar para que el menú se anime aunque el juego esté parado.
        if (menu != null)
        {
            foreach (Animator anim in menu.GetComponentsInChildren<Animator>(true))
            {
                anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            }
        }

        CerrarMenu();
    }

    private void Update()
    {
        bool pulsado = OVRInput.GetDown(botonPausa, mando);
#if UNITY_EDITOR
        pulsado |= UnityEngine.InputSystem.Keyboard.current != null
                    && UnityEngine.InputSystem.Keyboard.current[teclaEditor].wasPressedThisFrame;
#endif
        if (pulsado)
        {
            AlternarMenu();
        }

        if (EstaEnPausa && seguirMirada)
        {
            SeguirMirada();
        }
    }

    private bool siguiendo = false;

    // Sigue la mirada con retraso: si giras la cabeza más de "anguloMuerto", el menú
    // se desliza hasta volver a quedar delante; si no, se queda quieto para poder usarlo.
    private void SeguirMirada()
    {
        if (cabeza == null)
        {
            return;
        }
        CalcularObjetivo(out Vector3 posObjetivo, out Quaternion rotObjetivo);

        Vector3 haciaMenu = menu.transform.position - cabeza.position;
        haciaMenu.y = 0f;
        Vector3 delante = rotObjetivo * Vector3.forward;
        float angulo = Vector3.Angle(haciaMenu, delante);

        // También se recoloca si te has desplazado (joystick) y el menú se ha quedado lejos.
        if (angulo > anguloMuerto || Vector3.Distance(menu.transform.position, posObjetivo) > 0.5f)
        {
            siguiendo = true;
        }
        else if (angulo < 2f && Vector3.Distance(menu.transform.position, posObjetivo) < 0.05f)
        {
            siguiendo = false;
        }

        if (siguiendo)
        {
            float t = 1f - Mathf.Exp(-suavizado * Time.unscaledDeltaTime);
            menu.transform.position = Vector3.Lerp(menu.transform.position, posObjetivo, t);
            menu.transform.rotation = Quaternion.Slerp(menu.transform.rotation, rotObjetivo, t);
        }
    }

    public void AlternarMenu()
    {
        if (EstaEnPausa)
        {
            CerrarMenu();
        }
        else
        {
            AbrirMenu();
        }
    }

    public void AbrirMenu()
    {
        ColocarDelanteDelUsuario();
        menu.SetActive(true);
        EstaEnPausa = true;
        if (congelarTiempo)
        {
            Time.timeScale = 0f;
        }
        alPausar?.Invoke();
        Debug.Log("Juego en pausa");
    }

    // Conectar también al botón "Continuar" del menú (On Click).
    public void CerrarMenu()
    {
        if (menu != null)
        {
            menu.SetActive(false);
        }
        EstaEnPausa = false;
        Time.timeScale = 1f;
        alReanudar?.Invoke();
    }

    private void ColocarDelanteDelUsuario()
    {
        if (cabeza == null)
        {
            return;
        }
        CalcularObjetivo(out Vector3 pos, out Quaternion rot);
        menu.transform.SetPositionAndRotation(pos, rot);
        siguiendo = false;
    }

    private void CalcularObjetivo(out Vector3 posicion, out Quaternion rotacion)
    {

        // Solo la dirección horizontal de la mirada, para que el menú no quede inclinado.
        Vector3 delante = cabeza.forward;
        delante.y = 0f;
        if (delante.sqrMagnitude < 0.001f)
        {
            delante = Vector3.forward;
        }
        delante.Normalize();

        posicion = cabeza.position + delante * distancia + Vector3.up * alturaRelativa;
        // El Canvas mira en su +Z; lo orientamos para que su cara quede hacia el usuario.
        rotacion = Quaternion.LookRotation(delante, Vector3.up);
    }

    private void OnDestroy()
    {
        // Por seguridad, al cambiar de escena el tiempo vuelve a la normalidad.
        Time.timeScale = 1f;
        EstaEnPausa = false;
    }
}
