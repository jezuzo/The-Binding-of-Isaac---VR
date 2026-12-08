using UnityEngine;

// Hace que un sprite siga a otro objeto (por ejemplo, la llave) SIN ser su hijo.
// Así el sprite no hereda la rotación ni la escala que le aplica el Grabbable
// al cogerlo con el rayo. Se muestra solo cuando el objeto seguido está activo.
// Va en un objeto suelto en la jerarquía con SpriteRenderer + Billboard.cs.
[DefaultExecutionOrder(1000)]   // Después de que el Interaction SDK haya movido el objeto
public class SeguirObjeto : MonoBehaviour
{
    [SerializeField] private Transform objetivo;       // La raíz de la llave
    [SerializeField] private Vector3 desplazamiento;   // Por si quieres el dibujo un poco más arriba
    [SerializeField] private bool depurar = false;     // Muestra en consola la posición y escala del objetivo

    private Renderer[] renderers;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
    }

    private void LateUpdate()
    {
        bool visible = objetivo != null && objetivo.gameObject.activeInHierarchy;
        foreach (Renderer r in renderers)
        {
            r.enabled = visible;
        }
        if (!visible)
        {
            return;
        }

        transform.position = objetivo.position + desplazamiento;

        if (depurar)
        {
            Debug.Log($"Llave en {objetivo.position}, escala {objetivo.lossyScale}, sprite en {transform.position}");
        }
    }
}
