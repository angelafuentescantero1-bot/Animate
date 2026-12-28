using UnityEngine;
using UnityEngine.InputSystem;

public class BossNPC : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player;
    public Animator animator;

    [Header("Distancias")]
    public float umbralSaludo = 12f;        // Para Wave (interact_waving_player)
    public float umbralDeteccion = 8f;      // Para isWalking y jump
    public float umbralInteraccion = 2.5f;  // Para isInteracting (interact_player)

    [Header("Movimiento")]
    public float velocidad = 2f;

    [Header("Criterio Walk Away")]
    public bool criterioWalkAway = false;
    public float tiempoMaxInteractuando = 5f; // Segundos hablando antes de volver a su puesto

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private float contadorInteraccion = 0f;

    private bool yaHaSaltado = false;
    private bool yaHaSaludado = false;

    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        // Guarda su puesto original al empezar la escena
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    void Update()
    {
        // Pulsar H sigue sirviendo para forzar la vuelta a su puesto
        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
        {
            criterioWalkAway = true;
        }

        // 1. ESTADO WALK_AWAY: regresa a su puesto inicial y no sale hasta llegar
        if (criterioWalkAway)
        {
            animator.SetBool("isWalkingAway", true);
            animator.SetBool("isWalking", false);
            animator.SetBool("isInteracting", false);

            VolverASuPuesto();
            return;
        }
        else
        {
            animator.SetBool("isWalkingAway", false);
        }

        if (player == null) return;

        float distancia = Vector3.Distance(transform.position, player.position);

        // Si te acercas por primera vez a umbralDeteccion, salta una sola vez
        if (distancia < umbralDeteccion && !yaHaSaltado)
        {
            animator.SetTrigger("jump");
            yaHaSaltado = true;
        }

        // 2. ESTADO INTERACT_PLAYER (Hablando)
        if (distancia < umbralInteraccion)
        {
            animator.SetBool("isInteracting", true);
            animator.SetBool("isWalking", false);
            MirarAlJugador();

            // Cuenta cuánto tiempo lleva hablando; si supera el límite, vuelve a su puesto
            contadorInteraccion += Time.deltaTime;
            if (contadorInteraccion >= tiempoMaxInteractuando)
            {
                criterioWalkAway = true;
                contadorInteraccion = 0f;
            }
        }
        // 3. ESTADO WALK_TO_PLAYER
        else if (distancia < umbralDeteccion)
        {
            contadorInteraccion = 0f;
            animator.SetBool("isInteracting", false);
            animator.SetBool("isWalking", true);
            CaminarHaciaJugador();
        }
        // 4. ESTADO SALUDO (Wave)
        else if (distancia < umbralSaludo && !yaHaSaludado)
        {
            contadorInteraccion = 0f;
            animator.SetTrigger("Wave");
            yaHaSaludado = true;
            MirarAlJugador();
        }
        // 5. ESTADO IDLE
        else
        {
            contadorInteraccion = 0f;
            animator.SetBool("isInteracting", false);
            animator.SetBool("isWalking", false);
        }
    }

    void CaminarHaciaJugador()
    {
        MirarAlJugador();
        Vector3 objetivo = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);
    }

    void VolverASuPuesto()
    {
        Vector3 objetivo = new Vector3(posicionInicial.x, transform.position.y, posicionInicial.z);
        Vector3 direccion = (objetivo - transform.position).normalized;

        if (direccion != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(direccion);

        transform.position = Vector3.MoveTowards(transform.position, objetivo, velocidad * Time.deltaTime);

        // Cuando llega a su puesto original, sale de walk_away y vuelve a Idle
        if (Vector3.Distance(transform.position, objetivo) < 0.1f)
        {
            transform.rotation = rotacionInicial;
            criterioWalkAway = false;
            animator.SetBool("isWalkingAway", false);
        }
    }

    void MirarAlJugador()
    {
        Vector3 objetivo = new Vector3(player.position.x, transform.position.y, player.position.z);
        transform.LookAt(objetivo);
    }
}