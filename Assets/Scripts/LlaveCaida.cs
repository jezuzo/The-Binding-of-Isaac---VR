using System.Collections;
using UnityEngine;

// La llave aparece flotando sobre el cofre y, la primera vez que la sueltas
// tras cogerla con el rayo, pasa a tener gravedad y cae.
// Va en la raíz "Llave" (junto al Rigidbody y el Grabbable).
[RequireComponent(typeof(Rigidbody))]
public class LlaveCaida : MonoBehaviour
{
    private Rigidbody rb;
    private bool conFisica = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        // Empieza flotando.
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }

    // Conectar a InteractableUnityEventWrapper de la llave > When Unselect().
    public void AlSoltar()
    {
        // Si la llave se acaba de desactivar (se ha usado en la puerta), no hay nada que hacer.
        if (!conFisica && gameObject.activeInHierarchy)
        {
            StartCoroutine(ActivarFisica());
        }
    }

    private IEnumerator ActivarFisica()
    {
        // Se espera un frame: el Grabbable restaura el estado kinematic al soltar
        // y, si lo cambiáramos antes, nos lo pisaría.
        yield return null;
        conFisica = true;
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        Debug.Log("Llave soltada: ahora cae");
    }
}
