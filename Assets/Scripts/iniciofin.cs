using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class iniciofin : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text dialogueText;

    [Header("Dialogos de Inicio")]
    [TextArea(2, 5)]
    public string[] introDialogues =
    {"Ness...",
    "Ness, despierta...",
    "Parece ser que el mal se ha vuelto a apoderar del mundo",
    "Porky desaparecio despues de que vencieron a Gygas, pero parece que estuvo husmeando en varios lugares incluso en Fourside, y me temo lo peor...",
    "Es la estatua Mani Mani, parece que su maldad se ha vuelto a liberar y cosas muy raras están pasando",
    "Solo tu puedes detenerlo, Ness. ¡Despierta!"};

    [Header("Dialogos de Fin")]
    [TextArea(2, 5)]
    public string[] endingDialogues =
    {"Lo has logrado Ness!",
    "Has restaurado una vez mas la paz en nuestro mundo!",
    "Solo esperemos que porky no este haciendo de las suyas a donde sea que haya ido...",
    "Fin.",
    };

    [Header("Configuracion")]
    public float textSpeed = 0.04f;
    public string gameStartScene = "Onett";
    public string mainMenuScene = "main_menu";
    [Header("Spawn Tras Finalizar")]
    public Vector3 onettSpawnPosition = new Vector3(-766, 4, 1115);

    private string[] activeDialogues;
    private int currentIndex = 0;
    private bool isTyping = false;
    private bool sequenceFinished = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        activeDialogues = GameState.isEndingSequence ? endingDialogues : introDialogues;

        if (activeDialogues == null || activeDialogues.Length == 0)
        {
            FinishSequence();
            return;
        }

        ShowDialogue(0);

        if (movimiento_simple.Instance != null)
            movimiento_simple.Instance.puedeMoverse = false;
    }

    void Update()
    {
        if (sequenceFinished) return;

        if (Input.GetKeyDown(KeyCode.Return))
        {
            if (isTyping)
            {
                if (typingCoroutine != null)
                    StopCoroutine(typingCoroutine);
                dialogueText.text = activeDialogues[currentIndex];
                isTyping = false;
            }
            else
            {
                currentIndex++;
                if (currentIndex < activeDialogues.Length)
                    ShowDialogue(currentIndex);
                else
                    FinishSequence();
            }
        }
    }

    void ShowDialogue(int index)
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(TypeText(activeDialogues[index]));
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char c in text)
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(textSpeed);
        }

        isTyping = false;
    }

    void FinishSequence()
    {
        sequenceFinished = true;

        if (GameState.isEndingSequence)
        {
            GameState.isEndingSequence = false;

            if (movimiento_simple.Instance != null)
            {
                movimiento_simple ness = movimiento_simple.Instance;
                NessStats nessStats = ness.GetComponent<NessStats>();
                if (nessStats != null && ness != null)
                {
                    nessStats.ResetForNewGame();
                }
            }

            // Clear transient game state, then set a pending spawn so Ness
            // aparecerá en Onett con las coordenadas definidas en el inspector.
            GameState.ClearAll();
            GameState.SetPendingSpawn(onettSpawnPosition);
            if (movimiento_simple.Instance != null)
                movimiento_simple.Instance.puedeMoverse = true;
            SceneManager.LoadScene(mainMenuScene);
        }
        else
        {
            if (movimiento_simple.Instance != null)
                movimiento_simple.Instance.puedeMoverse = true;
            SceneManager.LoadScene(gameStartScene);
        }
    }
}
