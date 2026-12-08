using UnityEngine;
using UnityEngine.Events;

// Puerta cerrada con llave: desaparece cuando la llave se acerca lo suficiente.
// La llave se arrastra con el rayo (Ray Grab), así que se mide la distancia
// al punto más cercano del collider de la puerta.
// Va en la puerta (que tiene su collider para que no la atravieses).
public class Puerta : MonoBehaviour
{
    [SerializeField] private Transform llave;
    [SerializeField] private Collider colliderPuerta;       // Vacío = el collider de este objeto
    [SerializeField] private float distanciaApertura = 0.4f;

    [Header("Sonido")]
    [SerializeField] private AudioSource fuente;            // Opcional: de aquí se copia el grupo del Mixer (Efectos). Puede estar en la puerta
    [SerializeField] private AudioClip sonidoAbrir;

    [Header("Eventos")]
    public UnityEvent alAbrir;                              // Activar enemigos de la sala 2, avanzar el tutorial...

    private bool abierta = false;

    private void Awake()
    {
        if (colliderPuerta == null)
        {
            colliderPuerta = GetComponent<Collider>();
        }
    }

    private void Update()
    {
        if (abierta || llave == null || !llave.gameObject.activeInHierarchy || colliderPuerta == null)
        {
            return;
        }

        Vector3 puntoCercano = colliderPuerta.ClosestPoint(llave.position);
        if (Vector3.Distance(puntoCercano, llave.position) <= distanciaApertura)
        {
            Abrir();
        }
    }

    public void Abrir()
    {
        abierta = true;
        if (sonidoAbrir != null)
        {
            // La puerta se desactiva justo después, así que el sonido se reproduce en un
            // objeto temporal que sobrevive a la puerta (como el sonido de muerte del enemigo).
            GameObject temporal = new GameObject("SonidoPuerta");
            temporal.transform.position = transform.position;
            AudioSource s = temporal.AddComponent<AudioSource>();
            s.clip = sonidoAbrir;
            s.spatialBlend = 0f;   // 2D: se oye entero aunque estés lejos de la puerta (arrastras la llave a distancia)
            if (fuente != null)
            {
                s.outputAudioMixerGroup = fuente.outputAudioMixerGroup;   // Mismo grupo del Mixer (Efectos)
                s.volume = fuente.volume;
            }
            s.Play();
            Destroy(temporal, sonidoAbrir.length + 0.1f);
            Debug.Log($"Puerta: reproduciendo '{sonidoAbrir.name}' (grupo del Mixer: {(s.outputAudioMixerGroup != null ? s.outputAudioMixerGroup.name : "ninguno")})");
        }
        else
        {
            Debug.LogWarning("Puerta: no hay clip en 'Sonido Abrir'.");
        }
        alAbrir?.Invoke();
        Debug.Log("Puerta abierta");

        llave.gameObject.SetActive(false);   // La llave se "gasta"
        gameObject.SetActive(false);         // La puerta desaparece
    }
}
