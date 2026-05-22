using UnityEngine;
using UnityEngine.SceneManagement;

public class StarmanBattleManager : MonoBehaviour
{
    [Header("Starman Stats")]
    public int starmanMaxHP = 130;
    public int starmanCurrentHP = 130;

    [Header("Ataques Starman")]
    public int rayDamage = 28;
    public int pkStarRainDamage = 40;


    [Header("Probabilidades Starman (peso relativo)")]
    [Range(0, 100)] public int probRay = 55;
    [Range(0, 100)] public int probStarRain = 20;
    [Range(0, 100)] public int probShield = 15;

    [Header("Acciones de Ness")]
    public string accion0Nombre = "Golpear";
    public string accion1Nombre = "Usar Objeto";

    public string accion2Nombre = "PSI Curar";

    [Header("PSI")]
    public int psiHealCost = 8;
    public int psiHealAmount = 30;

    [Header("UI")]
    public BattleFrankieUI ui;

    [Header("Escenas")]
    public string winSceneName = "Moonside";
    public string loseSceneName = "Stonehedge";

    [Header("Spawn")]
    public Vector3 nessSpawnPosition = new Vector3(-735.566956f, 5.00338268f, 1097.89038f);

    private NessStats ness;
    private bool battleEnded = false;
    private bool tieneEscudo = false;

    private int originalAttack;
    private int originalDefense;

    private enum BattleState { Intro, PlayerTurn, EnemyTurn, Busy }
    private BattleState currentState;

    void Start()
    {
        if (movimiento_simple.Instance == null)
        {
            Debug.LogError("No se encontro movimiento_simple.Instance en batalla de Starman.");
            return;
        }

        ness = movimiento_simple.Instance.GetComponent<NessStats>();
        if (ness == null)
        {
            Debug.LogError("No se encontro NessStats en el jugador.");
            return;
        }

        if (ui == null)
            ui = FindFirstObjectByType<BattleFrankieUI>();

        if (ui == null)
        {
            Debug.LogError("No se encontro BattleFrankieUI en la escena de Starman.");
            enabled = false;
            return;
        }

        starmanCurrentHP = starmanMaxHP;
        originalAttack = ness.attack;
        originalDefense = ness.defense;
        ness.currentPP = ness.GetMaxPP();

        ui.SetActionNames(accion0Nombre, accion1Nombre, accion2Nombre);
        UpdateUI();
        ui.ShowMessage("¡Starman descendio del cielo!");
        currentState = BattleState.Intro;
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
                    StarmanTurn();
                break;

            case BattleState.Busy:
                if (Input.GetKeyDown(KeyCode.Return))
                    OpenActionMenu();
                break;
        }
    }

    void UpdateUI()
    {
        ui.UpdateStats(Mathf.Max(0, ness.currentHP), ness.currentPP, Mathf.Max(0, starmanCurrentHP));
    }

    void OpenActionMenu()
    {
        ui.ShowActionMenu();
        ui.ResetMenu();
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
        }
    }

    void Attack()
    {
        if (tieneEscudo)
        {
            tieneEscudo = false;
            ui.ShowMessage("¡El escudo de Starman absorbe el golpe!");
            currentState = BattleState.EnemyTurn;
            return;
        }

        int damage = Mathf.Max(1, ness.GetTotalAttack() + 2);
        starmanCurrentHP -= damage;
        UpdateUI();

        ui.ShowMessage("¡Ness golpeo a Starman por " + damage + " HP!");

        if (starmanCurrentHP <= 0) { WinBattle(); return; }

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
        currentState = BattleState.EnemyTurn;
    }

    void StarmanTurn()
    {
        int total = probRay + probStarRain + probShield;
        int roll = Random.Range(0, total);

        if (roll < probRay)
            RayLaunch();
        else if (roll < probRay + probStarRain)
            PKStarRain();
        else
            PKShield();

        UpdateUI();

        if (ness.currentHP <= 0) { LoseBattle(); return; }

        currentState = BattleState.Busy;
    }

    void RayLaunch()
    {
        int dmg = Mathf.Max(2, rayDamage - ness.GetTotalDefense());
        ness.currentHP -= dmg;
        ui.ShowMessage("¡Starman lanzo un rayo!\n-" + dmg + " HP");
    }

    void PKStarRain()
    {
        int dmg = Mathf.Max(2, pkStarRainDamage - ness.GetTotalDefense());
        ness.currentHP -= dmg;
        ui.ShowMessage("¡Starman uso PK Lluvia de Estrellas!\n-" + dmg + " HP");
    }

    void PKShield()
    {
        tieneEscudo = true;
        ui.ShowMessage("¡Starman activo PK Escudo!\nEl proximo ataque sera absorbido.");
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
        ness.beatStarman = true;
        ness.currentHP = ness.GetMaxHP();
        ness.currentPP = ness.GetMaxPP();
        ui.ShowMessage("¡Starman fue derrotado!");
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
        SceneManager.LoadScene(winSceneName);
    }

    void GoToGameOver() => SceneManager.LoadScene("game_over");
}