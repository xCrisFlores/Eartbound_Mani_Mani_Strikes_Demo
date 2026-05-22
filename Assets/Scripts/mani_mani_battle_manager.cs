using UnityEngine;
using UnityEngine.SceneManagement;

public class ManiManiBattleManager : MonoBehaviour
{
    [Header("Mani Mani Stats")]
    public int maniManiMaxHP = 500;
    public int maniManiCurrentHP = 500;

    [Header("Ataques Mani Mani")]
    public int golpeDamage = 43;

    [Header("PK Iman")]
    public int pkImanMinDrain = 2;
    public int pkImanMaxDrain = 5;

    [Header("Paralisis")]
    public int paralizisCost = 8;

    [Header("Luz Gloriosa")]
    public int luzGloriosaCost = 15;

    [Header("PP de Mani Mani")]
    public int maniManiMaxPP = 20;

    [Header("Probabilidades Mani Mani (peso relativo)")]
    [Range(0, 100)] public int probGolpe = 55;
    [Range(0, 100)] public int probPKIman = 15;
    [Range(0, 100)] public int probParalisis = 20;
    [Range(0, 100)] public int probLuzGloriosa = 10;

    [Header("Acciones de Ness")]
    public string accion0Nombre = "Golpear";
    public string accion1Nombre = "Usar Objeto";
    public string accion2Nombre = "PSI Curar";
    public string accion3Nombre = "PSI Rockin";

    [Header("PSI")]
    public int psiHealCost = 8;
    public int psiHealAmount = 50;
    public int rockinCost = 15;
    public int rockinDamage = 80;

    [Header("UI")]
    public BattleFrankieUI ui;

    [Header("Escenas")]
    public string winSceneName = "Onett";
    public string loseSceneName = "Moonside";

    [Header("Spawn")]
    public Vector3 nessSpawnPosition = new Vector3(-766, 4, 1098);

    private NessStats ness;
    private bool battleEnded = false;
    private int maniManiCurrentPP;
    private int paralisisCount = 0;
    private bool precisionReducida = false;
    private int luzTurnsRemaining = 0;

    private int originalAttack;
    private int originalDefense;

    private enum BattleState { Intro, PlayerTurn, EnemyTurn, Busy }
    private BattleState currentState;

    void Start()
    {
        if (movimiento_simple.Instance == null)
        {
            Debug.LogError("No se encontro movimiento_simple.Instance en batalla de Mani Mani.");
            return;
        }

        ness = movimiento_simple.Instance.GetComponent<NessStats>();
        if (ness == null)
        {
            Debug.LogError("No se encontro NessStats en el jugador.");
            return;
        }

        if (ui == null || ui.battleText == null)
            ui = ResolveBattleUI();

        if (ui == null)
        {
            Debug.LogError("No se encontro BattleFrankieUI en la escena de Mani Mani.");
            enabled = false;
            return;
        }

        maniManiCurrentHP = maniManiMaxHP;
        maniManiCurrentPP = maniManiMaxPP;
        originalAttack = ness.attack;
        originalDefense = ness.defense;
        ness.currentPP = ness.GetMaxPP();

        ui.SetActionNames(accion0Nombre, accion1Nombre, accion2Nombre, accion3Nombre);
        UpdateUI();
        ui.ShowMessage("¡La estatua Mani Mani desperto!");
        currentState = BattleState.Intro;
    }

    BattleFrankieUI ResolveBattleUI()
    {
        BattleFrankieUI[] allUi = FindObjectsByType<BattleFrankieUI>(FindObjectsSortMode.None);

        foreach (BattleFrankieUI candidate in allUi)
        {
            if (candidate == null) continue;
            if (!candidate.gameObject.activeInHierarchy) continue;
            if (candidate.battleText == null) continue;

            return candidate;
        }

        return null;
    }

    void Update()
    {
        if (battleEnded || ness == null || ui == null) return;

        switch (currentState)
        {
            case BattleState.Intro:
                if (Input.GetKeyDown(KeyCode.Return))
                    OpenActionMenu();
                break;

            case BattleState.PlayerTurn:
                int action = ui.HandleActionInput();
                if (action != -1)
                    ExecutePlayerAction(action);
                break;

            case BattleState.EnemyTurn:
                if (Input.GetKeyDown(KeyCode.Return))
                    ManiManiTurn();
                break;

            case BattleState.Busy:
                if (Input.GetKeyDown(KeyCode.Return))
                    OpenActionMenu();
                break;
        }
    }

    void UpdateUI()
    {
        ui.UpdateStats(Mathf.Max(0, ness.currentHP), ness.currentPP, Mathf.Max(0, maniManiCurrentHP));
    }

    void OpenActionMenu()
    {
        ui.ShowActionMenu();
        ui.ResetMenu();
        // Evitar mostrar mensajes modales aquí para que el menú de acciones
        // no se solape con ventanas de texto y provoque bucles al elegir acciones.
        currentState = BattleState.PlayerTurn;
    }

    void ExecutePlayerAction(int action)
    {
        currentState = BattleState.Busy;

        switch (action)
        {
            case 0: Attack(); break;
            case 1: UseObject(); break;
            case 2: UsePsiHeal(); break;
            case 3: UseRockin(); break;
        }
    }

    void Attack()
    {
        if (paralisisCount > 0)
        {
            paralisisCount--;
            ui.ShowMessage("¡Ness esta paralizado!\nNo puede atacar fisicamente.");
            EndPlayerTurnEffects();
            currentState = BattleState.EnemyTurn;
            return;
        }

        if (precisionReducida && Random.value > 0.75f)
        {
            ui.ShowMessage("¡Ness fallo el ataque!\nSu precision esta reducida.");
            EndPlayerTurnEffects();
            currentState = BattleState.EnemyTurn;
            return;
        }

        int damage = Mathf.Max(2, ness.GetTotalAttack() + 4);
        maniManiCurrentHP -= damage;
        UpdateUI();

        ui.ShowMessage("¡Ness golpeo a Mani Mani por " + damage + " HP!");

        if (maniManiCurrentHP <= 0) { WinBattle(); return; }

        EndPlayerTurnEffects();
        currentState = BattleState.EnemyTurn;
    }

    void UseObject()
    {
        if (!ness.TryUseLastHealingItem(out string itemName, out int healAmount))
        {
            ui.ShowMessage("No tienes objetos de curacion.");
            currentState = BattleState.Busy;
            return;
        }

        ness.currentHP = Mathf.Min(ness.currentHP + healAmount, ness.GetMaxHP());
        UpdateUI();

        ui.ShowMessage("Ness se comio " + itemName + " y recupero " + healAmount + " HP.");
        EndPlayerTurnEffects();
        currentState = BattleState.EnemyTurn;
    }

    void UsePsiHeal()
    {
        if (ness.currentPP < psiHealCost)
        {
            ui.ShowMessage("No tienes PP suficiente.");
            currentState = BattleState.Busy;
            return;
        }

        ness.currentPP -= psiHealCost;
        ness.currentHP = Mathf.Min(ness.currentHP + psiHealAmount, ness.GetMaxHP());
        UpdateUI();

        ui.ShowMessage("¡Ness uso PSI y recupero " + psiHealAmount + " HP!");
        EndPlayerTurnEffects();
        currentState = BattleState.EnemyTurn;
    }

    void UseRockin()
    {
        if (ness.currentPP < rockinCost)
        {
            ui.ShowMessage("No tienes PP suficiente para Rockin.");
            currentState = BattleState.Busy;
            return;
        }

        ness.currentPP -= rockinCost;
        int damage = rockinDamage;
        maniManiCurrentHP -= damage;
        UpdateUI();

        ui.ShowMessage("¡Ness lanzo Rockin!\n-" + damage + " HP");

        if (maniManiCurrentHP <= 0) { WinBattle(); return; }

        EndPlayerTurnEffects();
        currentState = BattleState.EnemyTurn;
    }

    void ManiManiTurn()
    {
        int total = probGolpe + probPKIman + probParalisis + probLuzGloriosa;
        int roll = Random.Range(0, total);

        if (roll < probGolpe)
            Golpe();
        else if (roll < probGolpe + probPKIman)
            PKIman();
        else if (roll < probGolpe + probPKIman + probParalisis)
        {
            if (maniManiCurrentPP >= paralizisCost)
                Paralisis();
            else
                Golpe();
        }
        else
        {
            if (maniManiCurrentPP >= luzGloriosaCost)
                LuzGloriosa();
            else
                Golpe();
        }

        UpdateUI();

        if (ness.currentHP <= 0) { LoseBattle(); return; }

        currentState = BattleState.Busy;
    }

    void Golpe()
    {
        int dmg = Mathf.Max(2, golpeDamage - ness.GetTotalDefense());
        ness.currentHP -= dmg;
        ui.ShowMessage("¡Mani Mani golpeo a Ness!\n-" + dmg + " HP");
    }

    void PKIman()
    {
        int drain = Random.Range(pkImanMinDrain, pkImanMaxDrain + 1);
        drain = Mathf.Min(drain, ness.currentPP);
        ness.currentPP -= drain;
        ui.ShowMessage("¡Mani Mani uso PK Iman!\nNess perdio " + drain + " PP.");
    }

    void Paralisis()
    {
        maniManiCurrentPP -= paralizisCost;
        float r = Random.value;
        if (r < 0.70f)
            paralisisCount = 1;
        else if (r < 0.90f)
            paralisisCount = 2;
        else
            paralisisCount = 3;
        ui.ShowMessage("¡Mani Mani paralizo a Ness!\nSus ataques fisicos seran bloqueados (" + paralisisCount + " vez/veces).");
    }

    void LuzGloriosa()
    {
        maniManiCurrentPP -= luzGloriosaCost;
        bool tieneProteccion = ness.giftmoon;
        if (!tieneProteccion)
        {
            if (Random.value < 0.75f)
            {
                ness.currentHP = 0;
                ui.ShowMessage("¡Mani Mani emitio una luz gloriosa!\n¡Ness fue eliminado de un golpe!");
            }
            else
            {
                precisionReducida = true;
                luzTurnsRemaining = 3;
                ui.ShowMessage("¡Mani Mani emitio una luz gloriosa!\nFallo el golpe fatal, pero la precision de Ness bajo al 75%.");
            }
        }
        else
        {
            precisionReducida = true;
            luzTurnsRemaining = 3;
            ui.ShowMessage("¡Mani Mani emitio una luz gloriosa!\nLa precision de Ness bajo al 75%.");
        }
    }

    void EndPlayerTurnEffects()
    {
        if (luzTurnsRemaining > 0)
        {
            luzTurnsRemaining--;
            if (luzTurnsRemaining <= 0)
                precisionReducida = false;
        }
    }

    void RestoreStats()
    {
        ness.attack = originalAttack;
        ness.defense = originalDefense;
    }

    void WinBattle()
    {
        battleEnded = true;
        RestoreStats();
        ness.beatManiMani = true;
        ness.currentHP = ness.GetMaxHP();
        ness.currentPP = ness.GetMaxPP();
        ui.ShowMessage("¡Mani Mani fue destruido!");
        GameState.isEndingSequence = true;
        Invoke(nameof(GoToNextMap), 2f);
    }

    void LoseBattle()
    {
        battleEnded = true;
        RestoreStats();
        ui.ShowMessage("Ness fue derrotado...");
        GameState.SetReturnData(loseSceneName, nessSpawnPosition);
        Invoke(nameof(GoToGameOver), 2f);
    }

    void GoToNextMap()
    {
        ness.transform.position = nessSpawnPosition;
        SceneManager.LoadScene("inicio");
    }

    void GoToGameOver() => SceneManager.LoadScene("game_over");
}