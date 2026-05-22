using UnityEngine;
using UnityEngine.SceneManagement;

public class game_over : MonoBehaviour
{
    [Header("Selector")]
    public Transform chevron;
    public float chevronOptionContinueX = -135f;
    public float chevronOptionRestartX = 195f;

    [Header("Escenas")]
    public string gameOverSceneName = "game_over";
    public string mainMenuSceneName = "main_menu";
    public string fallbackContinueScene = "Onett";

    private int currentOptionIndex = 0;

    void Start()
    {
        SetChevronToCurrentOption();
    }

    void Update()
    {
        HandleHorizontalNavigation();

        if (Input.GetKeyDown(KeyCode.Return))
            ConfirmOption();
    }

    void HandleHorizontalNavigation()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
        {
            currentOptionIndex = 0;
            SetChevronToCurrentOption();
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
        {
            currentOptionIndex = 1;
            SetChevronToCurrentOption();
        }
    }

    void SetChevronToCurrentOption()
    {
        if (chevron == null) return;

        Vector3 position = chevron.localPosition;
        position.x = currentOptionIndex == 0 ? chevronOptionContinueX : chevronOptionRestartX;
        chevron.localPosition = position;
    }

    void ConfirmOption()
    {
        if (currentOptionIndex == 0)
            ContinueFromGameOver();
        else
            RestartFromZero();
    }

    void ContinueFromGameOver()
    {
        string sceneToLoad = GameState.hasReturnData && !string.IsNullOrEmpty(GameState.returnScene)
            ? GameState.returnScene
            : fallbackContinueScene;

        if (GameState.hasReturnData)
            GameState.SetPendingSpawn(GameState.returnPosition);

        if (movimiento_simple.Instance != null)
        {
            NessStats ness = movimiento_simple.Instance.GetComponent<NessStats>();
            if (ness != null)
            {
                ness.currentHP = ness.GetMaxHP();
                ness.currentPP = ness.GetMaxPP();
            }
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    void RestartFromZero()
    {
        if (movimiento_simple.Instance != null)
        {
            NessStats ness = movimiento_simple.Instance.GetComponent<NessStats>();
            if (ness != null)
                ness.ResetForNewGame();
        }

        // Clear transient state but ensure Onett spawn is set to the fixed
        // starting coordinate so the player always appears at the same spot.
        GameState.ClearAll();
        GameState.SetPendingSpawn(new Vector3(-766f, 4f, 1115f));
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
