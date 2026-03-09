using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun; // <--- NECESARIO

// Cambiamos a MonoBehaviourPun para poder usar RPCs
public class GeneradorEdificios : MonoBehaviourPun
{
    // --- ESTRUCTURAS ---
    [System.Serializable]
    public struct ConfiguracionSuelo 
    {
        public string nombre;       
        public Transform suelo;     
        public int cantidadObjetos; 
    }

    [Header("--- 1. OBJETOS GRANDES (Fijos) ---")]
    public GameObject[] prefabsGrandes;
    public Transform[] spawnPointsGrandes;

    [Header("--- 2. OBJETOS PEQUEÑOS (Aleatorios) ---")]
    public GameObject[] prefabsPequeños;
    public ConfiguracionSuelo[] pisosParaPequeños;

    [Header("--- AJUSTES GENERALES ---")]
    public LayerMask capasDeObstaculos; 
    public int intentosMaximos = 100;

    // --- NUEVA FUNCIÓN PRINCIPAL ---
    // Esta es la que llamará el GameManager en lugar de GenerarTodo()
public void IniciarGeneracionSincronizada()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            int semillaAleatoria = Random.Range(0, 999999);
            
            // FORZAMOS LA OBTENCIÓN DEL COMPONENTE
            PhotonView myPV = GetComponent<PhotonView>();

            if (myPV != null)
            {
                Debug.Log("Enviando semilla RPC: " + semillaAleatoria);
                myPV.RPC("GenerarMapaConSemilla", RpcTarget.AllBuffered, semillaAleatoria);
            }
            else
            {
                Debug.LogError("¡CRÍTICO! El objeto GeneradorEdificios NO TIENE PhotonView.");
            }
        }
    }

    [PunRPC]
    void GenerarMapaConSemilla(int seed)
    {
        Debug.Log("Generando mapa con semilla: " + seed);

        // CLAVE DEL ÉXITO: Inicializamos el generador de números aleatorios
        // Con esto, Random.Range dará los mismos resultados en todos los PCs
        Random.InitState(seed);

        // Ahora ejecutamos la lógica normal, pero será idéntica para todos
        GenerarTodo();
    }

    // --- FUNCIONES INTERNAS (Privadas para que nadie las llame por error) ---

    void BorrarTodo()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }

    public void GenerarTodo()
    {
        BorrarTodo(); 
        GenerarGrandes();
        GenerarPequeños();
    }

    // ... (El resto de tus funciones GenerarGrandes y GenerarPequeños SE MANTIENEN IGUAL) ...
    
    void GenerarGrandes()
    {
        if (prefabsGrandes.Length == 0) return;

        foreach (Transform sp in spawnPointsGrandes)
        {
            if (sp != null)
            {
                GameObject prefab = prefabsGrandes[Random.Range(0, prefabsGrandes.Length)];
                Quaternion rotacion = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                
                // IMPORTANTE: Usamos Instantiate normal (Local).
                // Como la semilla es igual, todos crean el objeto en el mismo sitio a la vez.
                // No hace falta PhotonNetwork.InstantiateRoomObject para props estáticos (ahorra ancho de banda).
                GameObject nuevoObjeto = Instantiate(prefab, sp.position, rotacion);
                nuevoObjeto.transform.parent = this.transform;
            }
        }
    }

    void GenerarPequeños()
    {
        if (prefabsPequeños.Length == 0) return;

        foreach (ConfiguracionSuelo config in pisosParaPequeños)
        {
            if (config.suelo != null)
            {
                SpawnPequeñosEnSuelo(config);
            }
        }
    }

    void SpawnPequeñosEnSuelo(ConfiguracionSuelo config)
    {
        Renderer sueloRenderer = config.suelo.GetComponent<Renderer>();
        if (sueloRenderer == null) return;

        Bounds boundsSuelo = sueloRenderer.bounds;
        int generados = 0;
        int intentos = 0;

        while (generados < config.cantidadObjetos && intentos < intentosMaximos)
        {
            intentos++;
            GameObject prefabElegido = prefabsPequeños[Random.Range(0, prefabsPequeños.Length)];
            
            Collider colPrefab = prefabElegido.GetComponent<Collider>();
            if (colPrefab == null) colPrefab = prefabElegido.GetComponentInChildren<Collider>();
            
            if (colPrefab == null) continue;

            Vector3 tamañoObjeto = Vector3.Scale(colPrefab.bounds.extents, prefabElegido.transform.localScale); 

            float randomX = Random.Range(boundsSuelo.min.x, boundsSuelo.max.x);
            float randomZ = Random.Range(boundsSuelo.min.z, boundsSuelo.max.z);
            float spawnY = boundsSuelo.max.y; 

            Vector3 spawnPos = new Vector3(randomX, spawnY, randomZ);
            Quaternion rotacion = Quaternion.Euler(0, Random.Range(0, 360), 0);
            Vector3 centroChequeo = spawnPos + new Vector3(0, tamañoObjeto.y, 0); 

            Collider[] colisiones = Physics.OverlapBox(centroChequeo, tamañoObjeto * 0.9f, rotacion, capasDeObstaculos);

            if (colisiones.Length == 0)
            {
                GameObject nuevoObjeto = Instantiate(prefabElegido, spawnPos, rotacion);
                nuevoObjeto.transform.parent = this.transform; 
                generados++;
            }
        }
    }
}