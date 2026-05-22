using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class starman_battle : MonoBehaviour
{
    [Header("Diálogo")]
    [TextArea] public string mensaje = "...Zzzzt... ...Zzzzt... Intruso detectado ...Zzzzt... ...Zzzzt... Activando protocolo de defensa...";

    [Header("UI")]
    public GameObject dialogoPanel;
    public TMP_Text dialogoText;

    [Header("Escena")]
    public string battleSceneName = "starman_battle";

    private bool started = false;
    private bool panelAbierto = false;

    void Awake()
    {
        if (dialogoPanel != null)
            dialogoPanel.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (started) return;
        if (!other.CompareTag("Ness")) return;

        started = true;
        AbrirPanel();
    }

    void Update()
    {
        if (!panelAbierto) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Escape))
        {
            CerrarPanel();
            SceneManager.LoadScene(battleSceneName);
        }
    }

    void AbrirPanel()
    {
        if (dialogoPanel == null) return;

        dialogoText.text = mensaje;
        dialogoPanel.SetActive(true);
        panelAbierto = true;

        if (movimiento_simple.Instance != null)
            movimiento_simple.Instance.puedeMoverse = false;
    }

    void CerrarPanel()
    {
        if (dialogoPanel != null)
            dialogoPanel.SetActive(false);

        panelAbierto = false;

        if (movimiento_simple.Instance != null)
            movimiento_simple.Instance.puedeMoverse = true;
    }
}
