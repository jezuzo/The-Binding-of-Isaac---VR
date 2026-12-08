using UnityEngine;
using UnityEngine.Events;

// Cuenta los enemigos de una sala y lanza un evento cuando mueren todos.
// Uno por sala: "Sala1_Enemigos" y "Sala2_Enemigos".
// Los de la sala 2 empiezan desactivados (activarAlEmpezar = false) para que
// no te persigan a través de la pared; los activa la puerta al abrirse.
public class ContadorEnemigos : MonoBehaviour
{
    [SerializeField] private Enemigo[] enemigos;
    [SerializeField] private bool activarAlEmpezar = true;

    [Header("Eventos")]
    public UnityEvent alEliminarTodos;

    private int muertos = 0;
    private bool completado = false;

    private void Awake()
    {
        foreach (Enemigo e in enemigos)
        {
            if (e != null)
            {
                e.alMorir.AddListener(EnemigoMuerto);
                e.gameObject.SetActive(activarAlEmpezar);
            }
        }
    }

    // Conectar al evento "Al Abrir" de la puerta (para la sala 2).
    public void ActivarEnemigos()
    {
        foreach (Enemigo e in enemigos)
        {
            if (e != null)
            {
                e.gameObject.SetActive(true);
            }
        }
    }

    private void EnemigoMuerto()
    {
        if (completado)
        {
            return;
        }
        muertos++;
        Debug.Log($"{name}: {muertos}/{enemigos.Length} enemigos eliminados");
        if (muertos >= enemigos.Length)
        {
            completado = true;
            alEliminarTodos?.Invoke();
        }
    }
}
