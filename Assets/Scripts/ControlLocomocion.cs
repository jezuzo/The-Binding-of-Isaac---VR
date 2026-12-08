using UnityEngine;
using UnityEngine.UI;
using Oculus.Interaction.Locomotion;

// Versión ampliada del ControlLocomocion de la P4.
// Además de cambiar el modo con el Toggle, al empezar aplica el estado inicial
// del Toggle, para que la casilla y el modo real coincidan desde el principio.
public class ControlLocomocion : MonoBehaviour
{
    [Header("Referencia al Locomotion Setting")]
    [SerializeField] private MovingSetting movingSetting;

    [Header("Toggle del menú")]
    [SerializeField] private Toggle toggle;                 // El Toggle de modo de locomoción
    [SerializeField] private bool marcadoEsSlide = true;    // true: marcado = Slide, desmarcado = Teleport

    private void Start()
    {
        // Sincroniza el modo con lo que muestra la casilla al empezar.
        if (toggle != null)
        {
            SetModeFromToggle(toggle.isOn);
        }
    }

    // Conectar a On Value Changed (Boolean) del Toggle.
    public void SetModeFromToggle(bool isOn)
    {
        if (movingSetting == null)
        {
            Debug.LogWarning("No se ha asignado el objeto MovingSetting en el Inspector.");
            return;
        }

        bool slide = (isOn == marcadoEsSlide);
        if (slide)
        {
            movingSetting.ControllerMovement.Value = MovingSetting.MovementStyle.Slide;
            Debug.Log("Modo Slide activado desde la UI");
        }
        else
        {
            movingSetting.ControllerMovement.Value = MovingSetting.MovementStyle.Teleport;
            Debug.Log("Modo Teleport activado desde la UI");
        }
    }
}
