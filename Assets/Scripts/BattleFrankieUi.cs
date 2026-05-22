using TMPro;
using UnityEngine;

public class BattleFrankieUI : MonoBehaviour
{
    [Header("HUD - siempre visible")]
    public TMP_Text playerHPText;
    public TMP_Text playerPPText;
    public TMP_Text enemyHPText;

    [Header("Mensaje de batalla")]
    public TMP_Text battleText;

    [Header("Acciones (en orden: Golpear, Trashonnet...)")]
    public TMP_Text[] actionTexts;
    public RectTransform chevron;

    public Vector2 chevronOffset = new Vector2(-150f, 0f);

    private int currentAction = 0;

    // =========================================
    // NOMBRES DE ACCIONES — los escribe el Manager
    // =========================================
    public void SetActionNames(params string[] nombres)
    {
        if (actionTexts == null) return;

        for (int i = 0; i < actionTexts.Length; i++)
        {
            if (actionTexts[i] == null) continue;

            actionTexts[i].text = i < nombres.Length ? nombres[i] : string.Empty;
        }
    }

    // =========================================
    // VISIBILIDAD
    // =========================================
    public void ShowMessage(string msg)
    {
        if (battleText != null)
        {
            SetElementVisible(battleText.gameObject, true);
            battleText.enabled = true;
            Color c = battleText.color;
            if (c.a <= 0f)
                battleText.color = new Color(c.r, c.g, c.b, 1f);
            battleText.text = msg;
        }

        if (actionTexts != null)
        {
            foreach (var t in actionTexts)
            {
                if (t != null)
                    SetElementVisible(t.gameObject, false);
            }
        }

        if (chevron != null)
            SetElementVisible(chevron.gameObject, false);
    }

    public void ShowActionMenu()
    {
        if (battleText != null)
            SetElementVisible(battleText.gameObject, false);

        if (actionTexts != null)
        {
            foreach (var t in actionTexts)
            {
                if (t != null)
                    SetElementVisible(t.gameObject, true);
            }
        }

        if (chevron != null)
            SetElementVisible(chevron.gameObject, true);
        UpdateChevron();
    }

    void SetElementVisible(GameObject go, bool visible)
    {
        if (go == null) return;

        if (visible)
            EnsureParentChainVisible(go.transform);

        go.SetActive(visible);
    }

    void EnsureParentChainVisible(Transform t)
    {
        Transform current = t;

        while (current != null)
        {
            if (!current.gameObject.activeSelf)
                current.gameObject.SetActive(true);

            CanvasGroup cg = current.GetComponent<CanvasGroup>();
            if (cg != null && cg.alpha <= 0f)
                cg.alpha = 1f;

            current = current.parent;
        }
    }

    // =========================================
    // HP / PP / Enemy HP
    // =========================================
    public void UpdateStats(int playerHP, int playerPP, int enemyHP)
    {
        playerHPText.text = playerHP.ToString();
        playerPPText.text = playerPP.ToString();

        if (enemyHPText != null)
            enemyHPText.text = enemyHP.ToString();
    }

    // =========================================
    // INPUT ACCIONES (horizontal: A/D o ←/→)
    // =========================================
    public int HandleActionInput()
    {
        if (actionTexts == null || actionTexts.Length == 0)
            return -1;

        bool goRight = Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow);
        bool goLeft = Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow);

        if (goRight)
        {
            currentAction = (currentAction + 1) % actionTexts.Length;
            UpdateChevron();
        }
        else if (goLeft)
        {
            currentAction = (currentAction - 1 + actionTexts.Length) % actionTexts.Length;
            UpdateChevron();
        }

        if (Input.GetKeyDown(KeyCode.Return))
            return currentAction;

        return -1;
    }

    // =========================================
    // CHEVRON
    // =========================================
    void UpdateChevron()
    {
        if (chevron == null || actionTexts == null || actionTexts.Length == 0)
            return;

        if (currentAction < 0 || currentAction >= actionTexts.Length || actionTexts[currentAction] == null)
            return;

        RectTransform selectedAction = actionTexts[currentAction].rectTransform;

        // If both UI elements share parent, keep anchored positioning as before.
        if (chevron.parent == selectedAction.parent)
        {
            Vector2 textPos = selectedAction.anchoredPosition;
            chevron.anchoredPosition = textPos + chevronOffset;
            return;
        }

        // If parents differ (e.g. hierarchy was reorganized), position in world space.
        Vector3 targetWorld = selectedAction.position + new Vector3(chevronOffset.x, chevronOffset.y, 0f);
        chevron.position = targetWorld;
    }

    // =========================================
    // RESET
    // =========================================
    public void ResetMenu()
    {
        currentAction = 0;
        UpdateChevron();
    }
}