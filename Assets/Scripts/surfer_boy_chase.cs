using UnityEngine;

public class SurferBoyDetect : MonoBehaviour
{
    [Header("Persecución")]
    public float velocidad = 70f;

    [Header("Distancia de captura")]
    public float distanciaCaptura = 50f;

    [Header("Teletransporte")]
    public Vector3 destinoNess = new Vector3(-772.566956f, 5.00338268f, 1097.89038f);
    public float delayRegreso = 1f;

    private Transform objetivo;
    private Vector3 posicionInicial;
    private Rigidbody rb;
    private bool persiguiendo = false;
    private bool atrapado = false;

    void Awake()
    {
        posicionInicial = transform.position;

        rb = gameObject.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.freezeRotation = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ness")) return;
        if (atrapado) return;

        Debug.Log("Ness detectado — persiguiendo");
        objetivo = other.transform;
        persiguiendo = true;
        movimiento_simple.Instance.puedeMoverse = false;
    }

    void FixedUpdate()
    {
        if (!persiguiendo || objetivo == null || atrapado) return;

        Vector3 dir = objetivo.position - transform.position;
        dir.y = 0f;
        float dist = dir.magnitude;

        if (dist <= distanciaCaptura)
        {
            Atrapar();
            return;
        }

        rb.MovePosition(transform.position + dir.normalized * velocidad * Time.fixedDeltaTime);
    }

    void Atrapar()
    {
        atrapado = true;
        persiguiendo = false;

        movimiento_simple.Instance.transform.position = destinoNess;
        movimiento_simple.Instance.puedeMoverse = true;

        Invoke(nameof(Regresar), delayRegreso);
    }

    void Regresar()
    {
        rb.MovePosition(posicionInicial);
        atrapado = false;
    }
}