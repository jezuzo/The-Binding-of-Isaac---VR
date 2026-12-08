using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

// Enemigo que persigue al jugador en línea recta, recibe las lágrimas (IGolpeable),
// parpadea en rojo al recibir daño, gruñe de cerca y se desactiva al morir.
// Va en la raíz del enemigo, junto a un CapsuleCollider y un AudioSource.
// Al morir se desactiva (no se destruye) y lanza el evento Al Morir.
public class Enemigo : MonoBehaviour, IGolpeable
{
    [Header("Objetivo")]
    [SerializeField] private Transform jugador;               // CenterEyeAnchor (si se deja vacío, se busca la cámara principal)

    [Header("Movimiento")]
    [SerializeField] private float velocidad = 1.2f;
    [SerializeField] private float radioDeteccion = 8f;       // Empieza a perseguir a esta distancia
    [SerializeField] private float distanciaParada = 0.6f;    // No se mete dentro del jugador
    [SerializeField] private bool volador = false;            // false: anda a la altura a la que lo colocas. true: flota
    [SerializeField] private float alturaVuelo = 1.4f;        // Solo si es volador (altura sobre el suelo)
    [SerializeField] private float amplitudOscilacion = 0.1f; // Solo si es volador: sube y baja un poco

    [Header("Vida")]
    [SerializeField] private float vidaMaxima = 3f;
    [SerializeField] private float empujeAlRecibir = 0.15f;   // Retroceso al recibir una lágrima

    [Header("Feedback")]
    [SerializeField] private SpriteRenderer[] sprites;        // Cabeza, piernas... (todos parpadean al recibir daño)
    [FormerlySerializedAs("colorDanio")]
    [SerializeField] private Color colorDaño = new Color(1f, 0.3f, 0.3f);
    [SerializeField] private AudioSource fuenteEfectos;       // AudioSource 3D del enemigo, Output = Efectos
    [FormerlySerializedAs("sonidoDanio")]
    [SerializeField] private AudioClip sonidoDaño;
    [SerializeField] private AudioClip sonidoMuerte;
    [SerializeField] private AudioSource fuenteGrunido;       // AudioSource 3D en bucle (hijo "Grunido"), se oye solo de cerca

    [Header("Eventos")]
    public UnityEvent alMorir;                                // Lo usa ContadorEnemigos (y lo que queráis añadir)

    private float vida;
    private Color[] coloresOriginales = new Color[0];
    private float desfase;

    private void Awake()
    {
        coloresOriginales = new Color[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        {
            coloresOriginales[i] = sprites[i] != null ? sprites[i].color : Color.white;
        }
        desfase = Random.Range(0f, 10f);
    }

    private void OnEnable()
    {
        // Se llama al activarse el enemigo (al empezar o cuando lo activa ContadorEnemigos).
        vida = vidaMaxima;
        PintarSprites(false);

        // Cada enemigo empieza el gruñido en un punto distinto del clip, para que no suenen sincronizados.
        if (fuenteGrunido != null && fuenteGrunido.clip != null)
        {
            fuenteGrunido.loop = true;
            fuenteGrunido.time = Random.Range(0f, fuenteGrunido.clip.length);
            fuenteGrunido.Play();
        }
    }

    private void Start()
    {
        if (jugador == null && Camera.main != null)
        {
            jugador = Camera.main.transform;
        }
    }

    private void Update()
    {
        // El audio no se congela con Time.timeScale = 0, así que el gruñido se pausa a mano.
        if (fuenteGrunido != null)
        {
            if (MenuPausa.EstaEnPausa && fuenteGrunido.isPlaying)
            {
                fuenteGrunido.Pause();
            }
            else if (!MenuPausa.EstaEnPausa && !fuenteGrunido.isPlaying)
            {
                fuenteGrunido.UnPause();
            }
        }

        if (jugador == null || MenuPausa.EstaEnPausa)
        {
            return;
        }

        // Se persigue la posición del jugador en el plano horizontal (sin cambiar la altura del enemigo).
        Vector3 objetivo = new Vector3(jugador.position.x, transform.position.y, jugador.position.z);
        float distancia = Vector3.Distance(transform.position, objetivo);

        if (distancia <= radioDeteccion && distancia > distanciaParada)
        {
            transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);
        }

        if (volador)
        {
            // Mantener la altura de vuelo con una pequeña oscilación.
            Vector3 p = transform.position;
            p.y = alturaVuelo + Mathf.Sin((Time.time + desfase) * 3f) * amplitudOscilacion;
            transform.position = p;
        }
    }

    public void RecibirImpacto(float daño)
    {
        vida -= daño;

        // Retroceso en dirección contraria al jugador.
        if (jugador != null && empujeAlRecibir > 0f)
        {
            Vector3 dir = transform.position - jugador.position;
            dir.y = 0f;
            transform.position += dir.normalized * empujeAlRecibir;
        }

        if (vida <= 0f)
        {
            Morir();
            return;
        }

        if (fuenteEfectos != null && sonidoDaño != null)
        {
            fuenteEfectos.PlayOneShot(sonidoDaño);
        }
        if (sprites.Length > 0 && gameObject.activeInHierarchy)
        {
            StopAllCoroutines();
            StartCoroutine(Parpadeo());
        }
    }

    private void Morir()
    {
        if (sonidoMuerte != null)
        {
            // El enemigo se desactiva, así que el sonido se reproduce en un objeto temporal.
            GameObject temporal = new GameObject("SonidoMuerteEnemigo");
            temporal.transform.position = transform.position;
            AudioSource fuente = temporal.AddComponent<AudioSource>();
            fuente.clip = sonidoMuerte;
            fuente.spatialBlend = 1f;
            if (fuenteEfectos != null)
            {
                fuente.outputAudioMixerGroup = fuenteEfectos.outputAudioMixerGroup;
            }
            fuente.Play();
            Destroy(temporal, sonidoMuerte.length + 0.1f);
        }

        Debug.Log($"{name} eliminado");
        alMorir?.Invoke();
        gameObject.SetActive(false);
    }

    private IEnumerator Parpadeo()
    {
        PintarSprites(true);
        yield return new WaitForSeconds(0.1f);
        PintarSprites(false);
    }

    private void PintarSprites(bool conDaño)
    {
        for (int i = 0; i < sprites.Length && i < coloresOriginales.Length; i++)
        {
            if (sprites[i] != null)
            {
                sprites[i].color = conDaño ? colorDaño : coloresOriginales[i];
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radioDeteccion);
    }
}
