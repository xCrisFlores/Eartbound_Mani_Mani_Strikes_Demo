/* using UnityEngine;

// Va en un GameObject HIJO con el collider PEQUEÑO (Capsule, Is Trigger ON)
public class SurferBoyHit : MonoBehaviour
{
    [Header("Teletransporte")]
    public Vector3 destinoNess = new Vector3(-772.566956f, 5.00338268f, 1097.89038f);

    [Header("Delay para regresar al origen (segundos)")]
    public float delayRegreso = 1f;

    private bool atrapado = false;
    private SurferBoyDetect detect;

    void Awake()
    {
        detect = GetComponentInParent<SurferBoyDetect>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ness")) return;
        if (detect == null || !detect.persiguiendo) return;
        if (atrapado) return;

        atrapado = true;

        detect.Detener();

        movimiento_simple.Instance.transform.position = destinoNess;
        movimiento_simple.Instance.puedeMoverse = true;

        // Regresar a posición inicial tras el delay y resetear
        Invoke(nameof(Regresar), delayRegreso);
    }

    void Regresar()
    {
        transform.root.position = detect.posicionInicial;
        atrapado = false;
    }
} */