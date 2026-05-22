using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class frankie_battle : MonoBehaviour
{
    [Header("Diálogo")]
    [TextArea] public string mensaje = "Ness? no recuerdo ese nombre, mucho menos el rostro de alguien tan ridiculo como el tuyo";

    [Header("UI")]
    public GameObject dialogoPanel;
    public TMP_Text dialogoText;

    private bool started = false;
    private bool panelAbierto = false;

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
        if (started) return;
        if (!other.CompareTag("Ness")) return;

        started = true;
        AbrirPanel();
    }

    // =========================================
    // UPDATE — espera Enter o Esc para transicionar
    // =========================================
    void Update()
    {
        if (!panelAbierto) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
        {
            CerrarPanel();
            SceneManager.LoadScene("frankie_battle");
        }
    }

    // =========================================
    // PANEL
    // =========================================
    void AbrirPanel()
    {
        if (dialogoPanel == null) return;

        dialogoText.text = mensaje;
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
}