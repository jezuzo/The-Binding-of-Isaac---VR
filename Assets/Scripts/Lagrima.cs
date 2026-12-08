using UnityEngine;

// Comportamiento de cada lágrima: vuela recta, al llegar a su alcance cae
// por gravedad y al chocar se destruye (con sonido de salpicadura opcional).
// Va en el prefab de la lágrima, junto a un Rigidbody y un SphereCollider.
[RequireComponent(typeof(Rigidbody))]
public class Lagrima : MonoBehaviour
{
    [SerializeField] private float alcance = 0.8f;           // Segundos de vuelo recto antes de caer
    [SerializeField] private float vidaMaxima = 4f;          // Se destruye aunque no choque
    [SerializeField] private float daño = 1f;
    [SerializeField] private AudioClip sonidoImpacto;
    [SerializeField] private UnityEngine.Audio.AudioMixerGroup grupoEfectos; // Opcional: grupo "Efectos"
    [SerializeField] private bool depurarChoques = false;    // Muestra en consola con qué choca cada lágrima

    private Rigidbody rb;
    private float tiempoVida = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        Destroy(gameObject, vidaMaxima);
    }

    private void Update()
    {
        tiempoVida += Time.deltaTime;
        if (!rb.useGravity && tiempoVida >= alcance)
        {
            rb.useGravity = true;
        }
    }

    private void OnCollisionEnter(Collision choque)
    {
        if (depurarChoques)
        {
            Debug.Log($"Lágrima chocó con: {choque.collider.name} (capa {LayerMask.LayerToName(choque.collider.gameObject.layer)})");
        }

        // Si lo golpeado implementa IGolpeable (por ejemplo, un enemigo), recibe el daño.
        IGolpeable objetivo = choque.collider.GetComponentInParent<IGolpeable>();
        if (objetivo != null)
        {
            objetivo.RecibirImpacto(daño);
        }

        if (sonidoImpacto != null)
        {
            ReproducirImpacto(choque.GetContact(0).point);
        }

        Destroy(gameObject);
    }

    // Crea un AudioSource 3D temporal para que el sonido pase por el Audio Mixer
    // (AudioSource.PlayClipAtPoint no permite elegir el grupo del Mixer).
    private void ReproducirImpacto(Vector3 punto)
    {
        GameObject temporal = new GameObject("SonidoImpactoLagrima");
        temporal.transform.position = punto;
        AudioSource fuente = temporal.AddComponent<AudioSource>();
        fuente.clip = sonidoImpacto;
        fuente.spatialBlend = 1f;
        fuente.minDistance = 0.5f;
        fuente.maxDistance = 10f;
        fuente.pitch = Random.Range(0.9f, 1.1f);
        fuente.outputAudioMixerGroup = grupoEfectos;
        fuente.Play();
        Destroy(temporal, sonidoImpacto.length + 0.1f);
    }
}

// Interfaz para cualquier objeto que pueda recibir lágrimas (enemigos, cacas, rocas...).
public interface IGolpeable
{
    void RecibirImpacto(float daño);
}
