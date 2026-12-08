using UnityEngine;
using TMPro;

// Tutorial por pasos con un texto flotante que se coloca encima del objeto
// relevante en cada momento (enemigo, cofre, llave, puerta...).
// Cada paso avanza cuando ocurre su evento (se conectan en el Inspector).
// Va en un GameObject vacío "GestorTutorial".
public class GestorTutorial : MonoBehaviour
{
    [System.Serializable]
    public class Paso
    {
        [TextArea(2, 4)] public string mensaje;
        public Transform ancla;                              // Encima de qué objeto sale el texto (vacío = delante del jugador)
        public float margen = 0.25f;                         // Distancia por encima de la parte más alta del objeto
    }

    [Header("Texto flotante")]
    [SerializeField] private Transform panelTexto;           // Objeto con el TextMeshPro (y Billboard.cs)
    [SerializeField] private TMP_Text texto;
    [SerializeField] private Transform cabeza;               // CenterEyeAnchor, para los pasos sin ancla
    [Header("Texto en pantalla (pasos sin ancla)")]
    [SerializeField] private GameObject panelPantalla;        // Canvas en Screen Space - Camera (o su panel hijo)
    [SerializeField] private TMP_Text textoPantalla;          // Text - TextMeshPro (UI) dentro de ese Canvas

    public enum ModoSinAncla { FijoEnElMundo, FijoEnLaVista }
    [SerializeField] private ModoSinAncla modoSinAncla = ModoSinAncla.FijoEnElMundo;
    // FijoEnElMundo: aparece arriba delante de ti al empezar el paso y se queda quieto ahí.
    // FijoEnLaVista: siempre en la parte de arriba de lo que ves (se mueve con la cabeza).
    [SerializeField] private float distanciaSinAncla = 1.5f;   // Pasos sin ancla: distancia delante de los ojos
    [SerializeField] private float alturaSinAncla = 0.35f;     // Pasos sin ancla: cuánto por encima del centro de la vista
    [SerializeField] private float duracionMensajeFinal = 6f;
    [SerializeField] private float suavizadoTexto = 8f;        // Más alto = sigue al objeto más pegado

    [Header("Sonido")]
    [SerializeField] private AudioSource fuente;             // 2D, Output = Efectos
    [SerializeField] private AudioClip sonidoPaso;           // Suena al completar cada paso

    [Header("Pasos (en orden)")]
    [SerializeField] private Paso[] pasos =
    {
        new Paso { mensaje = "¡Dispara al enemigo!\nGatillo derecho (T en el simulador)" },
        new Paso { mensaje = "Ha aparecido un cofre.\nAcércate y agárralo para abrirlo\n(botón lateral / U en el simulador)" },
        new Paso { mensaje = "¡Una llave!\nApunta con el rayo y mantén el gatillo para cogerla" },
        new Paso { mensaje = "Lleva la llave hasta la puerta" },
        new Paso { mensaje = "Cuidado, ¡hay dos enemigos en la sala 2!" },
        new Paso { mensaje = "¡Sala completada!" },
    };

    private int pasoActual = 0;
    private bool ultimoConAncla = false;
    private Behaviour billboardTexto;        // El Billboard.cs del texto (se apaga en los pasos fijos en pantalla)
    private bool mostrarTutorial = true;     // Lo cambia el Toggle del menú de pausa
    private bool mensajeFinalOculto = false;

    private void Start()
    {
        billboardTexto = panelTexto.GetComponent("Billboard") as Behaviour;
        MostrarPaso(0);
    }

    private void LateUpdate()
    {
        // Sigue al ancla aunque se mueva (por ejemplo, el enemigo que te persigue o la llave en el rayo).
        // Se reevalúa cada frame: si el ancla aparece más tarde (el cofre sale un instante
        // después de matar al enemigo), el texto pasa de la pantalla a encima del objeto.
        if (pasoActual < pasos.Length && mostrarTutorial && !mensajeFinalOculto)
        {
            Colocar(pasos[pasoActual], false);
        }
    }

    // Función propia del menú de pausa: Toggle "Mostrar tutorial".
    // Conectar a On Value Changed (Boolean) del Toggle (marcado = se ven los textos).
    // Los pasos siguen avanzando aunque esté oculto; al volver a mostrarlo sale el paso actual.
    public void SetMostrarTutorial(bool visible)
    {
        mostrarTutorial = visible;
        ActualizarVisibilidad();
        Debug.Log(visible ? "Tutorial visible" : "Tutorial oculto");
    }

    // ---- Métodos para conectar a los eventos, en orden ----
    public void EnemigosSala1Eliminados() { Completar(0); }  // ContadorEnemigos Sala1 > Al Eliminar Todos
    public void CofreAbierto()            { Completar(1); }  // Cofre > Al Abrir
    public void LlaveCogida()             { Completar(2); }  // Wrapper de la llave > When Select()
    public void PuertaAbierta()           { Completar(3); }  // Puerta > Al Abrir
    public void EnemigosSala2Eliminados() { Completar(4); }  // ContadorEnemigos Sala2 > Al Eliminar Todos

    private void Completar(int paso)
    {
        // Solo avanza si es el paso en curso (evita saltos si un evento llega dos veces).
        if (paso != pasoActual)
        {
            return;
        }
        if (fuente != null && sonidoPaso != null)
        {
            fuente.PlayOneShot(sonidoPaso);
        }
        MostrarPaso(paso + 1);
    }

    private void MostrarPaso(int indice)
    {
        pasoActual = indice;
        ActualizarVisibilidad();
        if (indice >= pasos.Length)
        {
            return;
        }

        texto.text = pasos[indice].mensaje;
        if (textoPantalla != null)
        {
            textoPantalla.text = pasos[indice].mensaje;
        }
        Colocar(pasos[indice], true);
        Debug.Log($"Tutorial paso {indice}: {(pasos[indice].ancla != null ? "encima de " + pasos[indice].ancla.name : "sin ancla, modo " + modoSinAncla)}");

        // El último mensaje se oculta solo pasado un rato.
        if (indice == pasos.Length - 1)
        {
            Invoke(nameof(Ocultar), duracionMensajeFinal);
        }
    }

    private void Colocar(Paso paso, bool alEmpezarPaso)
    {
        bool conAncla = paso.ancla != null && paso.ancla.gameObject.activeInHierarchy;
        if (conAncla != ultimoConAncla || alEmpezarPaso)
        {
            ultimoConAncla = conAncla;
            Debug.Log(conAncla ? $"Tutorial: texto en el MUNDO encima de {paso.ancla.name}" : "Tutorial: texto en la PANTALLA (sin ancla)");
        }

        // Si hay Canvas de pantalla, los pasos sin ancla se muestran ahí y no en el mundo.
        if (panelPantalla != null)
        {
            bool visible = mostrarTutorial && pasoActual < pasos.Length && !mensajeFinalOculto;
            panelPantalla.SetActive(visible && !conAncla);
            panelTexto.gameObject.SetActive(visible && conAncla);
            if (!conAncla)
            {
                return;
            }
        }
        if (billboardTexto != null)
        {
            billboardTexto.enabled = conAncla || modoSinAncla == ModoSinAncla.FijoEnElMundo;
        }

        if (conAncla)
        {
            // Encima del objeto, mirando al jugador (lo gira el Billboard).
            Vector3 destino = PuntoEncima(paso.ancla) + Vector3.up * paso.margen;
            if (alEmpezarPaso)
            {
                panelTexto.position = destino;   // Al cambiar de paso, salta directamente
            }
            else
            {
                // Después lo sigue con suavizado, igual que el menú de pausa.
                float t = 1f - Mathf.Exp(-suavizadoTexto * Time.unscaledDeltaTime);
                panelTexto.position = Vector3.Lerp(panelTexto.position, destino, t);
            }
        }
        else if (cabeza != null && modoSinAncla == ModoSinAncla.FijoEnElMundo)
        {
            // Solo se coloca una vez, al empezar el paso: luego se queda quieto aunque te muevas.
            if (alEmpezarPaso)
            {
                Vector3 delante = cabeza.forward;
                delante.y = 0f;
                delante = delante.sqrMagnitude > 0.001f ? delante.normalized : Vector3.forward;
                panelTexto.position = cabeza.position + delante * distanciaSinAncla + Vector3.up * alturaSinAncla;
                panelTexto.rotation = Quaternion.LookRotation(delante, Vector3.up);
            }
        }
        else if (cabeza != null)
        {
            // Fijo en la parte de arriba de la vista, como un rótulo en pantalla:
            // se mueve con la cabeza, así que siempre está en el mismo sitio de lo que ves.
            panelTexto.position = cabeza.TransformPoint(new Vector3(0f, alturaSinAncla, distanciaSinAncla));
            panelTexto.rotation = cabeza.rotation;
        }
    }

    // Calcula el punto más alto de lo que se ve del ancla (sprites incluidos),
    // para que el texto quede encima del dibujo y no dentro del cuerpo.
    private Vector3 PuntoEncima(Transform ancla)
    {
        Renderer[] renderers = ancla.GetComponentsInChildren<Renderer>();
        bool hay = false;
        Bounds limites = new Bounds(ancla.position, Vector3.zero);
        foreach (Renderer r in renderers)
        {
            if (!r.enabled || r.transform.IsChildOf(panelTexto))
            {
                continue;
            }
            if (!hay)
            {
                limites = r.bounds;
                hay = true;
            }
            else
            {
                limites.Encapsulate(r.bounds);
            }
        }
        // X/Z del propio ancla (estables); solo la altura sale del dibujo.
        return new Vector3(ancla.position.x, limites.max.y, ancla.position.z);
    }

    private void Ocultar()
    {
        mensajeFinalOculto = true;
        ActualizarVisibilidad();
    }

    private void ActualizarVisibilidad()
    {
        bool hayMensaje = pasoActual < pasos.Length && !mensajeFinalOculto;
        panelTexto.gameObject.SetActive(mostrarTutorial && hayMensaje);
        if (panelPantalla != null)
        {
            panelPantalla.SetActive(false);   // Colocar() decide cuál de los dos se ve
            if (mostrarTutorial && hayMensaje)
            {
                Colocar(pasos[pasoActual], true);
            }
        }
    }
}
