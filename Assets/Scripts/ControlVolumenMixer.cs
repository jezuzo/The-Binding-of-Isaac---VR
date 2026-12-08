using UnityEngine;
using UnityEngine.Audio;

// Igual que ControlVolumenAudio de la P4, pero actúa sobre los grupos del
// Audio Mixer (Ambiente y Efectos) en lugar de sobre un solo AudioSource.
// Requiere exponer el parámetro Volume de cada grupo con los nombres de abajo.
public class ControlVolumenMixer : MonoBehaviour
{
    [Header("Referencia al Audio Mixer")]
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private string parametroAmbiente = "VolAmbiente";
    [SerializeField] private string parametroEfectos = "VolEfectos";

    // Slider de 0 a 1 -> On Value Changed (Single)
    public void CambiarVolumenAmbiente(float nuevoVolumen)
    {
        AplicarVolumen(parametroAmbiente, nuevoVolumen);
    }

    public void CambiarVolumenEfectos(float nuevoVolumen)
    {
        AplicarVolumen(parametroEfectos, nuevoVolumen);
    }

    private void AplicarVolumen(string parametro, float valor)
    {
        if (mixer == null)
        {
            Debug.LogWarning("ControlVolumenMixer: no se ha asignado el Audio Mixer.");
            return;
        }

        // El Mixer trabaja en decibelios: se convierte el valor lineal (0-1) a dB.
        float dB = (valor <= 0.0001f) ? -80f : Mathf.Log10(valor) * 20f;
        mixer.SetFloat(parametro, dB);
    }
}
