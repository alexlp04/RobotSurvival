using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI; 
using Photon.Pun;

public enum TipoEnemigo { Melee, Rango, Pasivo }

public class AI : MonoBehaviourPunCallbacks
{
    [Header("Configuración General")]
    public TipoEnemigo tipoEnemigo;
    public NavMeshAgent agent;
    
    [Header("Salud y Barra de Vida")]
    public float maxHealth = 100f;
    private float currentHealth;  
    
    public Slider healthBar;           
    public GameObject healthBarCanvas; 

    // El objetivo actual (puede cambiar si el jugador muere y renace)
    private Transform jugador; 

    [Header("Componente de Ataque")]
    public EnemyWeapon arma; 

    [Header("Sensores")]
    public float rangoVision = 15f;
    public float rangoAtaque = 10f;

    [Header("Patrulla Aleatoria")]
    public float rangoPatrulla = 10f;
    private Vector3 posicionInicial;


    void Start()
    {
        if (agent == null) agent = GetComponent<NavMeshAgent>();
        if (arma == null) arma = GetComponent<EnemyWeapon>();
        
        // Configurar vida inicial
        if (healthBar != null) healthBar.maxValue = maxHealth;
        if (healthBar != null) healthBar.value = maxHealth;
        currentHealth = maxHealth;
        
        posicionInicial = transform.position;

        // --- CAMBIO CLAVE ---
        // Iniciamos la rutina de búsqueda constante.
        // Así, si mueres y renaces, el enemigo detectará tu nuevo cuerpo automáticamente.
        StartCoroutine(BuscarJugadorRutina());
        
        // Si no es el Master Client, desactivamos el NavMeshAgent para evitar peleas de posición
        if (!PhotonNetwork.IsMasterClient)
        {
            agent.enabled = false;
        }
    }

    // --- RUTINA DE BÚSQUEDA INTELIGENTE ---
    IEnumerator BuscarJugadorRutina()
    {
        // Solo el Master Client tiene cerebro para buscar objetivos
        if (!PhotonNetwork.IsMasterClient) yield break;

        while (true)
        {
            EncontrarJugadorMasCercano();
            yield return new WaitForSeconds(0.5f); // Escaneamos 2 veces por segundo
        }
    }

    void EncontrarJugadorMasCercano()
    {
        GameObject[] jugadores = GameObject.FindGameObjectsWithTag("Player");
        float distanciaMasCorta = Mathf.Infinity;
        Transform posibleObjetivo = null;

        foreach (GameObject target in jugadores)
        {
            if (target == null) continue;

            float dist = Vector3.Distance(transform.position, target.transform.position);
            if (dist < distanciaMasCorta)
            {
                distanciaMasCorta = dist;
                posibleObjetivo = target.transform;
            }
        }

        // Asignamos el nuevo objetivo
        jugador = posibleObjetivo;
    }

    void Update()
    {
        // IMPORTANTE: Solo el Master Client calcula el movimiento.
        // Los demás jugadores reciben la posición por PhotonTransformView.
        if (!PhotonNetwork.IsMasterClient) return;

        // Si no hay jugador vivo, patrullamos o nos quedamos quietos
        if (jugador == null) 
        {
            Patrullar();
            return;
        }

        float distanciaAlJugador = Vector3.Distance(transform.position, jugador.position);

        if (distanciaAlJugador < rangoVision && tipoEnemigo != TipoEnemigo.Pasivo)
        {
            // --- MODO COMBATE ---
            if (tipoEnemigo == TipoEnemigo.Melee)
            {
                PerseguirJugador();
            }
            else if (tipoEnemigo == TipoEnemigo.Rango)
            {
                if (distanciaAlJugador <= rangoAtaque)
                {
                    if (agent.isActiveAndEnabled && agent.hasPath) agent.ResetPath();
                    
                    agent.isStopped = true;
                    agent.velocity = Vector3.zero; 

                    MirarAlJugador();

                    if (arma != null) arma.IntentarDisparar(jugador);
                }
                else
                {
                    if (agent.isActiveAndEnabled && agent.isStopped) agent.isStopped = false;
                    PerseguirJugador();
                    if (arma != null) arma.DetenerEfectos();
                }
            }   
        }
        else
        {
            // --- MODO PATRULLA (Si el jugador está lejos) ---
            agent.isStopped = false;
            Patrullar();
            if (arma != null) arma.DetenerEfectos();
        }
    }

    // ... (El resto de funciones auxiliares se mantienen igual, solo añadimos protecciones) ...

    void SetRandomDestination()
    {
        if (!agent.isActiveAndEnabled) return;
        Vector3 newPos = RandomNavSphere(transform.position, rangoPatrulla, -1);
        agent.SetDestination(newPos);
    }

    public static Vector3 RandomNavSphere(Vector3 origin, float dist, int layermask)
    {
        Vector3 randDirection = Random.insideUnitSphere * dist;
        randDirection += origin;
        NavMeshHit navHit;
        NavMesh.SamplePosition(randDirection, out navHit, dist, layermask);
        return navHit.position;
    }

    void MirarAlJugador()
    {
        if (jugador == null) return;
        Vector3 posicionSinAltura = new Vector3(jugador.position.x, transform.position.y, jugador.position.z);
        transform.LookAt(posicionSinAltura);
    }

    void PerseguirJugador()
    {
        if (agent.isActiveAndEnabled && jugador != null)
        {
            agent.destination = jugador.position;
        }
    }

    void Patrullar()
    {
        if (!agent.isActiveAndEnabled) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            IrAPuntoAleatorio();
        }
    }

    void IrAPuntoAleatorio()
    {
        if (!agent.isActiveAndEnabled) return;

        float randomX = Random.Range(-rangoPatrulla, rangoPatrulla);
        float randomZ = Random.Range(-rangoPatrulla, rangoPatrulla);

        Vector3 destinoAleatorio = posicionInicial + new Vector3(randomX, 0, randomZ);

        NavMeshHit hit;
        if (NavMesh.SamplePosition(destinoAleatorio, out hit, 2.0f, NavMesh.AllAreas))
        {
            agent.destination = hit.position;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoVision);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoAtaque);
        
        Vector3 centro = Application.isPlaying ? posicionInicial : transform.position;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(centro, new Vector3(rangoPatrulla * 2, 1, rangoPatrulla * 2));
    }

    // --- DAÑO Y MUERTE (SINCRONIZADO) ---

    [PunRPC] 
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        
        if (healthBar != null){
            healthBar.value = currentHealth;
        }

        if (currentHealth <= 0f)
        {
            // Solo ejecutamos la lógica de muerte UNA vez y si somos el dueño o Master
            if (photonView.IsMine || PhotonNetwork.IsMasterClient)
            {
                Die();
            }
        }
    }
    
    public void Die()
    {
        // Solo el Master Client avisa al GameManager para evitar duplicados en el contador
        if (PhotonNetwork.IsMasterClient)
        {
            if (GameManager.instance != null) 
            {
                GameManager.instance.EnemigoEliminado();
            }
            
            PhotonNetwork.Destroy(gameObject); 
        }
    }
}