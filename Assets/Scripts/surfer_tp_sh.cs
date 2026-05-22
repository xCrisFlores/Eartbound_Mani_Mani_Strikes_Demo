using TMPro;
using UnityEngine;

public class SurferBoy : MonoBehaviour
{


    [Header("Teletransporte")]
    public Vector3 destinoNess = new Vector3(-416, 5, 1084.69995f);
    public Vector3 destinoSurfer = new Vector3(-392, 18, 1125.69995f);

    public Vector3 origenNess = new Vector3(-107, 5, 973);
    public Vector3 origenSurfer = new Vector3(-0, 0, 0);



    [Header("UI")]
    public GameObject dialogoPanel;
    public TMP_Text dialogoText;

    private bool nessEnRango = false;
    private bool panelAbierto = false;
    private bool enDestino = false;
    private int interaccionesRealizadas = 0;

    // =========================================
    // AWAKE — panel oculto al inicio
    // =========================================
    void Awake()
    {
        if (dialogoPanel != null)
            dialogoPanel.SetActive(false);
    }

    // =========================================
    // TRIGGER
    // =========================================
    void OnTriggerEnter(Collider other)
    {
        if (interaccionesRealizadas >= 2) return;
        if (!other.CompareTag("Ness")) return;
        nessEnRango = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (interaccionesRealizadas >= 2) return;
        if (!other.CompareTag("Ness")) return;
        nessEnRango = false;
        CerrarPanel();
    }

    // =========================================
    // UPDATE
    // =========================================
    void Update()
    {
        if (interaccionesRealizadas >= 2) return;

        if (panelAbierto)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
            {
                CerrarPanel();
                Teletransportar();
            }
            return;
        }

        if (!nessEnRango) return;

        if (Input.GetKeyDown(KeyCode.Return))
            AbrirPanel();
    }

    // =========================================
    // PANEL
    // =========================================
    void AbrirPanel()
    {
        if (dialogoPanel == null) return;

        dialogoText.text = enDestino ? "Nos vamos?" : "¡Hey! En este momento soy tu amigo, mas adelante podria no serlo...";
        dialogoPanel.SetActive(true);
        panelAbierto = true;

        movimiento_simple.Instance.puedeMoverse = false;
    }

    void CerrarPanel()
    {
        if (dialogoPanel != null)
            dialogoPanel.SetActive(false);

        panelAbierto = false;
        movimiento_simple.Instance.puedeMoverse = true;
    }

    // =========================================
    // TELETRANSPORTE
    // =========================================
    void Teletransportar()
    {
        if (movimiento_simple.Instance == null) return;

        Transform nessTransform = movimiento_simple.Instance.transform;

        if (!enDestino)
        {
            nessTransform.position = destinoNess;
            transform.position = destinoSurfer;
        }
        else
        {
            nessTransform.position = origenNess;
            transform.position = origenSurfer;
        }

        RotarY(transform, -180f);
        nessEnRango = false;
        panelAbierto = false;
        movimiento_simple.Instance.puedeMoverse = true;
        enDestino = !enDestino;
        interaccionesRealizadas++;

        if (interaccionesRealizadas >= 2)
            DesactivarInteraccion();
    }

    void DesactivarInteraccion()
    {
        Collider collider = GetComponent<Collider>();
        if (collider != null)
            collider.enabled = false;

        enabled = false;
    }

    void RotarY(Transform objetivo, float grados)
    {
        Vector3 rotacionActual = objetivo.eulerAngles;
        objetivo.rotation = Quaternion.Euler(rotacionActual.x, rotacionActual.y + grados, rotacionActual.z);
    }
}