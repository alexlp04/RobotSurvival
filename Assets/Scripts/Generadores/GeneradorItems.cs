using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorItems : MonoBehaviour
{
    [Header("Configuración")]
    public Transform[] suelos;          // Arrastra tus suelos aquí
    public LayerMask capasObstaculos;   // Paredes, Cajas, etc.

    [Header("Prefabs de Items")]
    public GameObject[] itemPrefabs; 

    // Función principal que llama el GameManager
    public void GenerarItemsPorRonda(int rondaActual)
    {
        // 1. Limpieza (Opcional: Si quieres que se borren los que no cogiste la ronda anterior)
        BorrarItemsAntiguos();

        // 2. Calcular Cantidad según tu lógica
        int cantidadPorTipo = CalcularCantidad(rondaActual);

        // 3. Generar
        // Recorremos cada TIPO de objeto (ej: primero Botiquines, luego Munición...)
        foreach (GameObject prefab in itemPrefabs)
        {
            for (int i = 0; i < cantidadPorTipo; i++)
            {
                SpawnItem(prefab);
            }
        }
    }

    int CalcularCantidad(int ronda)
    {
        if (ronda <= 5) return 1;       // Rondas 1-5: 1 de cada
        else if (ronda <= 10) return 3; // Rondas 6-10: 3 de cada
        else return 5;                  // Rondas 11+: 5 de cada
    }

    void SpawnItem(GameObject prefab)
    {
        for (int i = 0; i < 20; i++) // 20 intentos para encontrar sitio
        {
            Transform suelo = suelos[Random.Range(0, suelos.Length)];
            Renderer r = suelo.GetComponent<Renderer>();
            if (r == null) continue;

            // Punto aleatorio en el suelo
            Vector3 randomPoint = new Vector3(
                Random.Range(r.bounds.min.x, r.bounds.max.x),
                r.bounds.max.y + 0.5f, // Un poco elevado para que no atraviese el suelo
                Random.Range(r.bounds.min.z, r.bounds.max.z)
            );

            // Chequeo de seguridad: ¿Hay algo ahí?
            // Usamos una esfera pequeña (0.5f) para ver si chocamos con una caja o pared
            if (!Physics.CheckSphere(randomPoint, 0.5f, capasObstaculos))
            {
                GameObject item = Instantiate(prefab, randomPoint, Quaternion.identity);
                
                // Efecto visual: Rotación aleatoria o flotando
                item.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
                
                // Lo hacemos hijo para organizar y poder borrarlos luego
                item.transform.parent = this.transform;
                return;
            }
        }
    }

    public void BorrarItemsAntiguos()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}