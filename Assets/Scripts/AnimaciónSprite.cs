using UnityEngine;

// Animación por fotogramas para sprites pixel art.
// Va en el hijo que tiene el SpriteRenderer (junto a Billboard.cs).
// Con "soloAlMoverse" solo anima mientras el enemigo se desplaza (por ejemplo,
// las piernas al andar) y, si está quieto, muestra el primer fotograma.
[RequireComponent(typeof(SpriteRenderer))]
public class AnimacionSprite : MonoBehaviour
{
    [SerializeField] private Sprite[] fotogramas;          // Fotogramas en orden (arrástralos desde el spritesheet troceado)
    [SerializeField] private float fotogramasPorSegundo = 10f;
    [SerializeField] private bool soloAlMoverse = false;    // true para la animación de andar
    [SerializeField] private float velocidadMinima = 0.05f; // m/s a partir de los cuales se considera que anda

    private SpriteRenderer sr;
    private Transform raiz;          // El enemigo (padre), para medir si se mueve
    private Vector3 posicionAnterior;
    private float tiempoAnimacion;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        raiz = transform.parent != null ? transform.parent : transform;
        posicionAnterior = raiz.position;
        tiempoAnimacion = Random.Range(0f, 1f);   // Para que no todos los enemigos vayan sincronizados
    }

    private void Update()
    {
        if (fotogramas == null || fotogramas.Length == 0 || Time.deltaTime <= 0f)
        {
            return;
        }

        bool animar = true;
        if (soloAlMoverse)
        {
            Vector3 desplazamiento = raiz.position - posicionAnterior;
            desplazamiento.y = 0f;
            animar = desplazamiento.magnitude / Time.deltaTime > velocidadMinima;
        }
        posicionAnterior = raiz.position;

        if (animar)
        {
            tiempoAnimacion += Time.deltaTime;
            int indice = (int)(tiempoAnimacion * fotogramasPorSegundo) % fotogramas.Length;
            sr.sprite = fotogramas[indice];
        }
        else
        {
            sr.sprite = fotogramas[0];   // Quieto: postura de reposo
        }
    }
}
