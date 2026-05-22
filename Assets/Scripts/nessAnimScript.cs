using UnityEngine;

public class nessAnimScript : MonoBehaviour
{
    public float velocidad = 5f;

    private Animator animator;
    private Rigidbody rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        Vector3 movimiento = new Vector3(horizontal, 0, vertical).normalized;

        // Movimiento
        transform.Translate(movimiento * velocidad * Time.deltaTime, Space.World);

        // Detectar si se mueve
        bool estaMoviendose = movimiento.magnitude > 0;

        // Cambiar animación
        animator.SetBool("isMoving", estaMoviendose);

        // Rotar hacia donde camina
        if (estaMoviendose)
        {
            transform.forward = movimiento;
        }
    }
}