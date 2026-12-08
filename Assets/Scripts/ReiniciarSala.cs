using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Función propia de la temática para el menú de pausa: reiniciar la sala.
// Guarda al empezar la posición, rotación y estado activo de todos los hijos
// de "raizSala" (enemigos, rocas, objetos agarrables...) y los restaura al pulsar
// el botón. También borra las lágrimas que queden en el aire.
// Alternativa: marcar "recargarEscena" para recargar la escena completa.
public class ReiniciarSala : MonoBehaviour
{
    [Header("Qué se reinicia")]
    [SerializeField] private Transform raizSala;          // Objeto padre con todo lo reiniciable de la sala
    [SerializeField] private bool recargarEscena = false; // true = recarga la escena entera (lo más simple)

    [Header("Después de reiniciar")]
    [SerializeField] private MenuPausa menuPausa;         // Para cerrar el menú tras reiniciar
    [SerializeField] private AudioSource fuenteEfectos;
    [SerializeField] private AudioClip sonidoReinicio;

    private struct EstadoInicial
    {
        public Transform t;
        public Vector3 posicion;
        public Quaternion rotacion;
        public bool activo;
    }

    private readonly List<EstadoInicial> estados = new List<EstadoInicial>();

    private void Start()
    {
        if (raizSala == null)
        {
            return;
        }

        // GetComponentsInChildren(true) incluye también los objetos desactivados.
        foreach (Transform t in raizSala.GetComponentsInChildren<Transform>(true))
        {
            if (t == raizSala)
            {
                continue;
            }
            estados.Add(new EstadoInicial
            {
                t = t,
                posicion = t.position,
                rotacion = t.rotation,
                activo = t.gameObject.activeSelf
            });
        }
    }

    // Conectar al botón "Reiniciar sala" del menú (On Click).
    public void Reiniciar()
    {
        if (recargarEscena)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        foreach (EstadoInicial e in estados)
        {
            if (e.t == null)
            {
                continue; // El objeto se destruyó durante la partida
            }

            e.t.SetPositionAndRotation(e.posicion, e.rotacion);
            e.t.gameObject.SetActive(e.activo);

            Rigidbody rb = e.t.GetComponent<Rigidbody>();
            if (rb != null && !rb.isKinematic)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }
        }

        // Borrar las lágrimas que sigan en la escena.
        foreach (Lagrima lagrima in FindObjectsByType<Lagrima>(FindObjectsSortMode.None))
        {
            Destroy(lagrima.gameObject);
        }

        if (fuenteEfectos != null && sonidoReinicio != null)
        {
            fuenteEfectos.PlayOneShot(sonidoReinicio);
        }

        if (menuPausa != null)
        {
            menuPausa.CerrarMenu();
        }

        Debug.Log("Sala reiniciada");
    }
}
