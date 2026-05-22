using UnityEngine;
using UnityEngine.SceneManagement;

public class movimiento_simple : MonoBehaviour
{
    [Header("Debug/Fijar Y")]
    public bool fijarY = true;
    public float valorY = 13f;
    [Header("Movimiento")]
    public float speed = 90f;
    public float jumpForce = 0f;
    [Header("Rotación")]
    public float rotationSpeed = 10f;

    [Header("Estado")]
    public bool puedeMoverse = true;

    private bool inBattle = false;

    private Rigidbody rb;
    private Animator animator;

    // Singleton accesible desde cualquier script
    public static movimiento_simple Instance { get; private set; }

    private int contadorSaltos = 0;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        rb = GetComponent<Rigidbody>();

        if (GameState.hasPendingSpawn)
        {
            transform.position = GameState.pendingSpawnPosition;
            GameState.ClearPendingSpawn();
        }

        inBattle =
            scene.name == "frankie_battle" ||
            scene.name == "starman_battle" ||
            scene.name == "mani_mani_battle";

        puedeMoverse = !inBattle;

        if (inBattle && rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }

    void Update()
    {
        if (fijarY && rb != null)
        {
            Vector3 pos = transform.position;
            pos.y = valorY;
            transform.position = pos;
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        }

        if (!puedeMoverse)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                rb.angularVelocity = Vector3.zero;
            }

            if (animator != null)
                animator.SetBool("isMoving", false);

            return;
        }

        MovimientoJugador();
        ManejarSalto();
    }

    void MovimientoJugador()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        bool moving = Mathf.Abs(x) > 0.1f || Mathf.Abs(z) > 0.1f;

        if (animator != null)
            animator.SetBool("isMoving", moving);

        Vector3 movement = new Vector3(x, 0, z) * speed;

        rb.linearVelocity = new Vector3(
            movement.x,
            rb.linearVelocity.y,
            movement.z
        );

        if (moving)
        {
            Vector3 direccion =
                new Vector3(x, 0, z);

            Quaternion rotacionObjetivo =
                Quaternion.LookRotation(direccion);

            transform.rotation =
                Quaternion.Slerp(
                    transform.rotation,
                    rotacionObjetivo,
                    rotationSpeed * Time.deltaTime
                );
        }
    }

    void ManejarSalto()
    {
        if (Input.GetKeyDown(KeyCode.Space) && contadorSaltos < 1)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                0,
                rb.linearVelocity.z
            );

            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            contadorSaltos++;
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("piso"))
            contadorSaltos = 0;
    }
}