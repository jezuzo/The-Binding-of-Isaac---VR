using UnityEngine;

// Dispara lágrimas al pulsar el gatillo del mando derecho (OVRInput),
// con cadencia limitada, sonido de efecto y vibración opcional.
// Va en un GameObject vacío de la escena (por ejemplo, "Isaac_Disparo").
public class DisparoLagrimas : MonoBehaviour
{
    public enum OrigenDisparo { Cabeza, MandoDerecho }

    [Header("Referencias")]
    [SerializeField] private GameObject prefabLagrima;          // Prefab con Rigidbody + Collider + Lagrima.cs
    [SerializeField] private Transform cabeza;                  // CameraRig/TrackingSpace/CenterEyeAnchor
    [SerializeField] private Transform manoDerecha;             // CameraRig/TrackingSpace/RightHandAnchor
    [SerializeField] private AudioSource fuenteEfectos;         // AudioSource con Output = grupo "Efectos" del Mixer
    [SerializeField] private AudioClip sonidoDisparo;
    [SerializeField] private Transform raizJugador;             // [BuildingBlock] Camera Rig (si se deja vacío, se usa la raíz de la cabeza)

    [Header("Ajustes de disparo")]
    [SerializeField] private OrigenDisparo origen = OrigenDisparo.Cabeza;
    [SerializeField] private OVRInput.Button botonDisparo = OVRInput.Button.PrimaryIndexTrigger;
    [SerializeField] private OVRInput.Controller mando = OVRInput.Controller.RTouch;
    [SerializeField] private bool disparoAutomatico = true;     // Mantener el gatillo = ráfaga
    [SerializeField] private float disparosPorSegundo = 3f;
    [SerializeField] private float velocidadLagrima = 6f;
    [SerializeField] private float separacionOjos = 0.06f;      // Alterna ojo izquierdo/derecho (solo en modo Cabeza)
    [SerializeField] private float alturaOjos = -0.05f;         // Un poco por debajo del centro de la vista

    [Header("Feedback")]
    [SerializeField] private bool vibrar = true;
    [SerializeField, Range(0.8f, 1.2f)] private float variacionTono = 1.1f;

    private float siguienteDisparo = 0f;
    private bool ojoDerecho = false;
    private Collider[] collidersJugador = new Collider[0];

    private void Start()
    {
        // Colliders del propio jugador (cápsula del locomotor, manos, mandos...).
        // Las lágrimas los ignorarán para no chocar con Isaac al salir.
        Transform raiz = raizJugador != null ? raizJugador : (cabeza != null ? cabeza.root : null);
        if (raiz != null)
        {
            collidersJugador = raiz.GetComponentsInChildren<Collider>(true);
        }
    }

    private void Update()
    {
        // Con el menú de pausa abierto no se dispara (el gatillo se usa para la UI).
        if (MenuPausa.EstaEnPausa)
        {
            return;
        }

        bool pulsado = disparoAutomatico
            ? OVRInput.Get(botonDisparo, mando)
            : OVRInput.GetDown(botonDisparo, mando);

        if (pulsado && Time.time >= siguienteDisparo)
        {
            Disparar();
            siguienteDisparo = Time.time + 1f / disparosPorSegundo;
        }
    }

    // Público para poder lanzarlo también desde un evento (por ejemplo, un botón de la UI).
    public void Disparar()
    {
        if (prefabLagrima == null)
        {
            Debug.LogWarning("DisparoLagrimas: no se ha asignado el prefab de la lágrima.");
            return;
        }

        Transform referencia = (origen == OrigenDisparo.Cabeza) ? cabeza : manoDerecha;
        if (referencia == null)
        {
            Debug.LogWarning("DisparoLagrimas: falta asignar la cabeza o la mano en el Inspector.");
            return;
        }

        Vector3 posicion = referencia.position + referencia.forward * 0.15f;
        if (origen == OrigenDisparo.Cabeza)
        {
            float lado = ojoDerecho ? separacionOjos : -separacionOjos;
            posicion += referencia.right * lado + referencia.up * alturaOjos;
            ojoDerecho = !ojoDerecho;
        }

        GameObject lagrima = Instantiate(prefabLagrima, posicion, referencia.rotation);
        Collider colliderLagrima = lagrima.GetComponent<Collider>();
        if (colliderLagrima != null)
        {
            foreach (Collider c in collidersJugador)
            {
                if (c != null)
                {
                    Physics.IgnoreCollision(colliderLagrima, c);
                }
            }
        }

        Rigidbody rb = lagrima.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = referencia.forward * velocidadLagrima;   // Unity 6: linearVelocity
        }

        if (fuenteEfectos != null && sonidoDisparo != null)
        {
            fuenteEfectos.pitch = Random.Range(2f - variacionTono, variacionTono);
            fuenteEfectos.PlayOneShot(sonidoDisparo);
        }

        if (vibrar)
        {
            StartCoroutine(Vibracion());
        }
    }

    private System.Collections.IEnumerator Vibracion()
    {
        OVRInput.SetControllerVibration(0.5f, 0.3f, mando);
        yield return new WaitForSecondsRealtime(0.05f);
        OVRInput.SetControllerVibration(0f, 0f, mando);
    }
}
