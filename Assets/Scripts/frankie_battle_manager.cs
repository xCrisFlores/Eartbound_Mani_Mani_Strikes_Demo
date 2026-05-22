using UnityEngine;
using UnityEngine.SceneManagement;

public class FrankieBattleManager : MonoBehaviour
{
    [Header("Frankie Stats")]
    public int frankieMaxHP = 80;
    public int frankieCurrentHP = 80;

    [Header("Ataques Frankie")]
    public int ataque1Damage = 13;
    public int ataque2Damage = 18;

    [Header("Probabilidades Frankie (peso relativo)")]
    [Range(0, 100)] public int probPunch = 50;
    [Range(0, 100)] public int probKick = 35;
    [Range(0, 100)] public int probDebuff = 15;

    [Header("Acciones de Ness")]
    public string accion0Nombre = "Golpear";
    public string accion1Nombre = "Usar Objeto";

    [Header("UI")]
    public BattleFrankieUI ui;

    [Header("Spawn")]
    public Vector3 nessSpawnPosition = new Vector3(-766f, 5f, 1101f);

    private NessStats ness;
    private bool battleEnded = false;

    private int originalAttack;
    private int originalDefense;

    private enum BattleState { Intro, PlayerTurn, EnemyTurn, Busy, Win, Lose }
    private BattleState currentState;

    // =========================================
    // START
    // =========================================
    void Start()
    {
        ness = movimiento_simple.Instance.GetComponent<NessStats>();

        frankieCurrentHP = frankieMaxHP;
        originalAttack = ness.attack;
        originalDefense = ness.defense;

        // Renderiza los nombres de acciones en el UI
        ui.SetActionNames(accion0Nombre, accion1Nombre);

        UpdateUI();
        ui.ShowMessage("¡Frankie apareció!");
        currentState = BattleState.Intro;
    }

    // =========================================
    // UPDATE
    // =========================================
    void Update()
    {
        if (battleEnded) return;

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
                    FrankieTurn();
                break;

            case BattleState.Busy:
                if (Input.GetKeyDown(KeyCode.Return))
                    OpenActionMenu();
                break;
        }
    }

    // =========================================
    // UI
    // =========================================
    void UpdateUI()
    {
        ui.UpdateStats(Mathf.Max(0, ness.currentHP), ness.GetMaxPP(), Mathf.Max(0, frankieCurrentHP));
    }

    void OpenActionMenu()
    {
        ui.ShowActionMenu();
        ui.ResetMenu();
        currentState = BattleState.PlayerTurn;
    }

    // =========================================
    // ACCIONES NESS
    // =========================================
    void ExecutePlayerAction(int action)
    {
        currentState = BattleState.Busy;
        switch (action)
        {
            case 0: Attack(); break;
            case 1: UseObject(); break;
        }
    }

    public void Attack()
    {
        int damage = Mathf.Max(1, ness.GetTotalAttack());
        frankieCurrentHP -= damage;
        UpdateUI();

        ui.ShowMessage("¡Ness golpeó a Frankie por " + damage + " HP!");

        if (frankieCurrentHP <= 0) { WinBattle(); return; }

        currentState = BattleState.EnemyTurn;
    }

    public void UseObject()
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
        currentState = BattleState.EnemyTurn;
    }

    // =========================================
    // TURNO FRANKIE — selección por peso
    // =========================================
    void FrankieTurn()
    {
        int total = probPunch + probKick + probDebuff;
        int roll = Random.Range(0, total);

        if (roll < probPunch)
            FrankieAttack1();
        else if (roll < probPunch + probKick)
            FrankieAttack2();
        else
            FrankieDebuffAttack();

        UpdateUI();

        if (ness.currentHP <= 0) { LoseBattle(); return; }

        currentState = BattleState.Busy;
    }

    void FrankieAttack1()
    {
        int dmg = Mathf.Max(1, ataque1Damage - ness.GetTotalDefense());
        ness.currentHP -= dmg;
        ui.ShowMessage("¡Frankie lanzó un puñetazo!\n-" + dmg + " HP");
    }

    void FrankieAttack2()
    {
        int dmg = Mathf.Max(1, ataque2Damage - ness.GetTotalDefense());
        ness.currentHP -= dmg;
        ui.ShowMessage("¡Frankie blandio su cuchillo!\n-" + dmg + " HP");
    }

    void FrankieDebuffAttack()
    {
        ness.attack = Mathf.Max(1, ness.attack - 2);
        ness.defense = Mathf.Max(0, ness.defense - 2);
        ui.ShowMessage("¡Frankie intimidó a Ness!\nAtaque y defensa bajaron.");
    }

    // =========================================
    // RESTORE / WIN / LOSE
    // =========================================
    void RestoreStats()
    {
        ness.attack = originalAttack;
        ness.defense = originalDefense;
    }

    void WinBattle()
    {
        battleEnded = true;
        RestoreStats();
        ness.beatFrankie = true;
        ness.currentHP = ness.GetMaxHP();
        ness.currentPP = ness.GetMaxPP();
        ui.ShowMessage("¡Frankie fue derrotado!");
        Invoke(nameof(GoToNextMap), 2f);
    }

    void LoseBattle()
    {
        battleEnded = true;
        RestoreStats();
        ui.ShowMessage("Ness fue derrotado...");
        GameState.SetReturnData("Onett", nessSpawnPosition);
        Invoke(nameof(GoToGameOver), 2f);
    }

    void GoToNextMap()
    {
        ness.transform.position = nessSpawnPosition;
        SceneManager.LoadScene("Stonehedge");
    }

    void GoToGameOver() => SceneManager.LoadScene("game_over");
}