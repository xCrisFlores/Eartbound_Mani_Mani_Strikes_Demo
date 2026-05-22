using TMPro;
using UnityEngine;

// Base — no se pone en ningún GameObject directamente
public abstract class PickupBase : MonoBehaviour
{
    [Header("UI")]
    public GameObject itemPanel;    // panel hijo del canvas
    public TMP_Text mensajeText;    // TMP hijo del mismo panel

    private bool nessEnRango = false;
    private bool recogido = false;
    private bool panelAbierto = false;

    protected NessStats ness;

    protected abstract void Desbloquear(NessStats ness);
    protected abstract string Nombre();
    protected abstract bool isTrash();

    // =========================================
    // TRIGGER
    // =========================================
    void OnTriggerEnter(Collider other)
    {
        if (recogido) return;
        if (!other.CompareTag("Ness")) return;

        ness = movimiento_simple.Instance.GetComponent<NessStats>();
        nessEnRango = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Ness")) return;

        nessEnRango = false;

        // Si salió sin recoger, ocultar panel si estaba abierto
        if (!recogido)
            OcultarPanel();
    }

    // =========================================
    // UPDATE
    // =========================================
    void Update()
    {
        bool enter = Input.GetKeyDown(KeyCode.Return);
        bool esc = Input.GetKeyDown(KeyCode.Escape);

        // Panel abierto esperando confirmación de lectura
        if (panelAbierto)
        {
            if (enter || esc)
            {
                OcultarPanel();

                // Si ya estaba recogido solo cerramos el panel
                if (recogido)
                    Destroy(gameObject);
            }
            return;
        }

        if (recogido) return;
        if (!nessEnRango) return;

        // Ness en rango y Enter → recoger
        if (enter)
            Recoger();
    }

    // =========================================
    // RECOGER
    // =========================================
    void Recoger()
    {
        if (ness == null) return;

        Desbloquear(ness);
        recogido = true;

        // Bloquear movimiento mientras el panel está abierto
        movimiento_simple.Instance.puedeMoverse = false;

        // Ocultar visualmente sin desactivar el GameObject
        // (si lo desactivamos, Update deja de correr y no podemos cerrar el panel)
        GetComponent<Collider>().enabled = false;
        foreach (var r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        MostrarPanel("Ness miro dentro " + (isTrash() ? "bote" : "el regalo") + " y ha encontrado: " + Nombre() + "!");
    }

    // =========================================
    // PANEL
    // =========================================
    void MostrarPanel(string msg)
    {
        if (itemPanel == null) return;

        if (mensajeText != null)
            mensajeText.text = msg;

        itemPanel.SetActive(true);  // activa panel + TMP hijo de un golpe
        panelAbierto = true;
    }

    void OcultarPanel()
    {
        if (itemPanel != null)
            itemPanel.SetActive(false);  // oculta panel + TMP hijo de un golpe

        panelAbierto = false;

        // Restaurar movimiento al cerrar
        movimiento_simple.Instance.puedeMoverse = true;
    }
}