using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

// Esto asegura que el objeto tenga sí o sí un CharacterController
public class PlayerMovement : MonoBehaviourPunCallbacks
{
    [Header("--- AJUSTES DE MOVIMIENTO ---")]
    public float speed = 5f;
    public float sprintMultiplier = 1.5f;
    
    [Header("--- AJUSTES DE STAMINA ---")]
    public KeyCode teclaSprint = KeyCode.LeftShift;
    public float costeSprint = 20f;
    public float recuperacionStamina = 10f;

    [Header("--- FÍSICA Y SALTO ---")]
    public float gravity = -9.81f;
    public float jumpHeight = 2f;
    
    [Header("--- DETECCIÓN DE SUELO ---")]
    public Transform groundCheck;
    public float sphereRadius = 0.3f;
    public LayerMask groundMask;
    public LayerMask objectMask;

    [Header("--- REFERENCIAS ---")]
    public Animator animator;
    private CharacterController controller;

    // Variables privadas de estado
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        // Asignamos el controller automáticamente
        controller = GetComponent<CharacterController>();

        // Advertencias de seguridad para la consola
        if (animator == null) Debug.LogWarning("PlayerMovement: No has asignado el 'Animator' en el inspector.");
        if (groundCheck == null) Debug.LogError("PlayerMovement: Falta asignar el objeto 'GroundCheck'.");
    }

    void Update()
    {
        // Solo procesamos el input si este es nuestro jugador
        if (photonView.IsMine) 
        {
            // 1. Física básica
            ChequearSuelo();

            // 2. Movimiento y Estamina
            ProcesarMovimiento();

            // 3. Salto
            ProcesarSalto();

            // 4. Gravedad final
            AplicarGravedad();
        }
    }

    // --------------------------------------------------------
    //                   FUNCIONES AUXILIARES
    // --------------------------------------------------------

    void ChequearSuelo()
    {
        if (groundCheck == null) return; // Evita error si olvidaste poner el groundCheck

        isGrounded = Physics.CheckSphere(groundCheck.position, sphereRadius, groundMask) || 
                         Physics.CheckSphere(groundCheck.position, sphereRadius, objectMask);

        // Si estamos en el suelo y la velocidad de caída es alta, la reseteamos
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }
    }

    void ProcesarMovimiento()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // Creamos el vector de dirección
        Vector3 move = transform.right * x + transform.forward * z;

        // Calculamos la velocidad final gestionando la estamina y el GameManager
        float velocidadActual = GestionarVelocidadYStamina(move);

        // Movemos el personaje
        controller.Move(move * velocidadActual * Time.deltaTime);

        // Actualizamos las animaciones
        ActualizarAnimaciones(x, z, velocidadActual > speed); // Pasamos si está corriendo o no
    }

    float GestionarVelocidadYStamina(Vector3 movimiento)
    {
        // 1. Detectar intenciones
        bool intentaCorrer = Input.GetKey(teclaSprint);
        bool seEstaMoviendo = movimiento.magnitude > 0.1f;
        
        // 2. Comprobar si existe el GameManager para evitar el NullReferenceException
        bool existeGameManager = (GameManager.instance != null);
        
        // 3. Comprobar energía (Si no hay GameManager, asumimos que tienes energía para no bloquear el juego)
        bool tieneEnergia = existeGameManager ? (GameManager.instance.stamina > 0) : true;

        // --- MÁQUINA DE ESTADOS DE SPRINT ---

        if (intentaCorrer && seEstaMoviendo)
        {
            if (tieneEnergia)
            {
                // CASO A: CORRIENDO (Gasta energía)
                if (existeGameManager) GameManager.instance.GastarStamina(costeSprint * Time.deltaTime);
                return speed * sprintMultiplier;
            }
            else
            {
                // CASO B: AGOTADO (Va lento y NO recupera mientras mantenga Shift)
                return speed;
            }
        }
        else
        {
            // CASO C: CAMINANDO O QUIETO (Recupera energía)
            if (existeGameManager) GameManager.instance.RecuperarStamina(recuperacionStamina * Time.deltaTime);
            return speed;
        }
    }

    void ActualizarAnimaciones(float x, float z, bool isSprinting)
    {
        if (animator == null) return; // Si no hay animator, salimos sin dar error

        animator.SetFloat("VelX", x);
        animator.SetFloat("VelZ", z);
        animator.SetBool("IsSprinting", isSprinting);
        
        // Lógica visual del salto
        if (isGrounded)
        {
            animator.SetBool("IsJumping", false);
        }
    }

    void ProcesarSalto()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            
            if (animator != null) animator.SetBool("IsJumping", true);
        }
    }

    void AplicarGravedad()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}