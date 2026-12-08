using UnityEngine;

// Hace que el objeto (sprite, fuego, enemigo...) mire siempre al jugador.
public class Billboard : MonoBehaviour
{
    [Tooltip("Cámara a la que mirar. Si se deja vacío, usa la Main Camera.")]
    public Transform target;

    [Tooltip("Girar solo en horizontal (recomendado en VR para no marear).")]
    public bool soloEjeY = true;

    void Start()
    {
        if (target == null && Camera.main != null)
            target = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (target == null)
        {
            if (Camera.main == null) return;
            target = Camera.main.transform;
        }

        // Dirección desde la cámara hacia el objeto
        Vector3 dir = transform.position - target.position;
        if (soloEjeY) dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        transform.rotation = Quaternion.LookRotation(dir);
    }
}
