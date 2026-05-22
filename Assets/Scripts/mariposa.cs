/* using UnityEngine;
using TMPro;

public class mariposa : MonoBehaviour
{
    public string[] dialogo =
    {
        "La mariposa ha hecho que Ness se relaje",
        "Tus puntos de energía y poder psíquico se han restablecido"
    };

    private int indiceDialogo = 0;
    private movimiento_simple playerMovement;

    private bool jugadorCerca = false;

    GameObject dialogoPanel;
    TextMeshProUGUI dialogoText;

    void Start()
    {
        dialogoPanel = GameObject.Find("Panel");
        dialogoText = dialogoPanel.GetComponentInChildren<TextMeshProUGUI>();

        dialogoPanel.SetActive(false);
    }

    void Update()
    {
        if (jugadorCerca && !dialogoPanel.activeSelf && Input.GetMouseButtonDown(0))
        {
            indiceDialogo = 0;
            MostrarDialogo();
        }
        else if (dialogoPanel.activeSelf && Input.GetMouseButtonDown(0))
        {
            indiceDialogo++;
            MostrarDialogo();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ness"))
        {
            jugadorCerca = true;
            playerMovement = other.GetComponent<movimiento_simple>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ness"))
        {
            jugadorCerca = false;
            dialogoPanel.SetActive(false);

            if (playerMovement != null)
            {
                playerMovement.puedeMoverse = true;
            }
        }
    }

    void MostrarDialogo()
    {
        if (indiceDialogo < dialogo.Length)
        {
            dialogoPanel.SetActive(true);
            dialogoText.text = dialogo[indiceDialogo];

            if (playerMovement != null)
            {
                playerMovement.puedeMoverse = false;
            }
        }
        else
        {
            dialogoPanel.SetActive(false);
            indiceDialogo = 0;

            if (playerMovement != null)
            {
                playerMovement.puedeMoverse = true;
            }
        }
    }
} */