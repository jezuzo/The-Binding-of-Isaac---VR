using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Cofre (sprite 2D con billboard) que aparece al limpiar la sala 1 y se abre al
// agarrarlo (interacción cercana). Al abrirse cambia al fotograma abierto y hace
// aparecer la llave encima.
// Va en la raíz del cofre, que debe estar ACTIVA en la escena: el script oculta
// el modelo y la llave en Awake y los muestra cuando toca.
public class Cofre : MonoBehaviour
{
    [Header("Partes")]
    [SerializeField] private GameObject modelo;            // Hijo con el sprite, el collider y la interacción (se oculta hasta aparecer)
    [SerializeField] private SpriteRenderer sprite;        // SpriteRenderer del cofre (con Billboard.cs)
    [SerializeField] private Sprite spriteCerrado;
    [SerializeField] private Sprite spriteAbierto;
    [SerializeField] private GameObject llave;             // La llave (empieza oculta)
    [SerializeField] private Transform puntoLlave;         // Dónde aparece la llave (encima del cofre)
    [SerializeField] private GameObject interaccionAgarre; // Objeto con el GrabInteractable, se desactiva tras abrir

    [Header("Respaldo de apertura (por si el agarre del SDK no lanza el evento)")]
    [SerializeField] private bool abrirConBotonCerca = true;   // Botón de agarre (U en el simulador) con la mano cerca
    [SerializeField] private Transform manoIzquierda;          // LeftHandAnchor
    [SerializeField] private Transform manoDerecha;            // RightHandAnchor
    [SerializeField] private float distanciaAgarre = 0.6f;     // Distancia de la mano al collider del cofre
    [SerializeField] private bool depurar = true;              // Muestra en consola la distancia al pulsar agarre

    [Header("Sonido")]
    [SerializeField] private AudioSource fuente;           // AudioSource 3D, Output = Efectos
    [SerializeField] private AudioClip sonidoAparecer;
    [SerializeField] private AudioClip sonidoAbrir;

    [Header("Eventos")]
    public UnityEvent alAparecer;
    public UnityEvent alAbrir;

    private bool abierto = false;

    private void Awake()
    {
        // Comprobaciones: si falta algo, se avisa en la consola en lugar de romperse.
        if (modelo == null)
        {
            Debug.LogError("Cofre: falta asignar 'Modelo' (el hijo con el sprite y el collider).", this);
            return;
        }
        if (modelo == gameObject)
        {
            Debug.LogError("Cofre: 'Modelo' no puede ser el mismo objeto que lleva Cofre.cs. Pon Cofre.cs en la raíz y arrastra el HIJO.", this);
            return;
        }
        if (llave == null)
        {
            Debug.LogWarning("Cofre: falta asignar 'Llave'.", this);
        }
        else if (!llave.scene.IsValid())
        {
            Debug.LogError("Cofre: en 'Llave' has arrastrado el prefab desde Project. Arrastra la llave de la JERARQUÍA.", this);
        }

        modelo.SetActive(false);
        if (sprite != null && spriteCerrado != null)
        {
            sprite.sprite = spriteCerrado;
        }
        if (llave != null)
        {
            llave.SetActive(false);
        }
        Debug.Log("Cofre preparado: oculto hasta que mueran los enemigos de la sala 1.");
    }

    private void Update()
    {
        if (!abrirConBotonCerca || abierto || modelo == null || !modelo.activeSelf)
        {
            return;
        }
        if (ManoCercaPulsando(manoIzquierda, OVRInput.Controller.LTouch) ||
            ManoCercaPulsando(manoDerecha, OVRInput.Controller.RTouch))
        {
            Abrir();
        }
    }

    private bool ManoCercaPulsando(Transform mano, OVRInput.Controller mando)
    {
        if (mano == null || !OVRInput.GetDown(OVRInput.Button.PrimaryHandTrigger, mando))
        {
            return false;
        }

        // Distancia al punto más cercano del collider del cofre (no a su pivote, que suele estar en el suelo).
        Collider col = modelo.GetComponentInChildren<Collider>();
        Vector3 punto = col != null ? col.ClosestPoint(mano.position) : modelo.transform.position;
        float distancia = Vector3.Distance(mano.position, punto);

        if (depurar)
        {
            Debug.Log($"Cofre: agarre con {mando}, mano a {distancia:F2} m del cofre (necesita <= {distanciaAgarre} m)");
        }
        return distancia <= distanciaAgarre;
    }

    // Conectar a ContadorEnemigos (Sala 1) > Al Eliminar Todos.
    public void Aparecer()
    {
        modelo.SetActive(true);
        StartCoroutine(Escalar(modelo.transform, 0.35f));
        Reproducir(sonidoAparecer);
        alAparecer?.Invoke();
    }

    // Conectar a InteractableUnityEventWrapper > When Select() del cofre.
    public void Abrir()
    {
        if (abierto || modelo == null || !modelo.activeSelf)
        {
            return;
        }
        abierto = true;

        if (interaccionAgarre != null)
        {
            interaccionAgarre.SetActive(false);   // Ya no se puede volver a agarrar
        }
        if (sprite != null && spriteAbierto != null)
        {
            sprite.sprite = spriteAbierto;
        }
        if (llave != null)
        {
            if (puntoLlave != null)
            {
                llave.transform.SetPositionAndRotation(puntoLlave.position, puntoLlave.rotation);
            }
            llave.SetActive(true);
            StartCoroutine(Escalar(llave.transform, 0.3f));
        }

        Reproducir(sonidoAbrir);
        alAbrir?.Invoke();
        Debug.Log("Cofre abierto");
    }

    // Pequeño efecto de "pop": crece desde 0 hasta su tamaño.
    private IEnumerator Escalar(Transform objeto, float duracion)
    {
        Vector3 final = objeto.localScale;
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            objeto.localScale = final * Mathf.SmoothStep(0f, 1f, t / duracion);
            yield return null;
        }
        objeto.localScale = final;
    }

    private void Reproducir(AudioClip clip)
    {
        if (fuente != null && clip != null)
        {
            fuente.PlayOneShot(clip);
        }
    }
}
