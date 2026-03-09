using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Photon.Pun; 

public class GeneradorEnemigos : MonoBehaviourPunCallbacks 
{
    [Header("Configuración de Mapa")]
    public Transform[] suelos;          
    public LayerMask capasAEvitar;   

    [Header("Configuración de Enemigos")]
    public GameObject[] enemyPrefabs; 
    
    public void IniciarOleada(int cantidadEnemigos)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            StartCoroutine(SpawnRutina(cantidadEnemigos));
        }
    }

    IEnumerator SpawnRutina(int cantidad)
    {
        for (int i = 0; i < cantidad; i++)
        {
            SpawnearUnEnemigoNetwork(); 
            yield return new WaitForSeconds(1f);
        }
    }

    void SpawnearUnEnemigoNetwork()
    {
        for (int i = 0; i < 10; i++)
        {
            Transform suelo = suelos[Random.Range(0, suelos.Length)];
            Renderer r = suelo.GetComponent<Renderer>();
            if (r == null) continue;

            Vector3 randomPoint = new Vector3(
                Random.Range(r.bounds.min.x, r.bounds.max.x),
                r.bounds.max.y,
                Random.Range(r.bounds.min.z, r.bounds.max.z)
            );

            NavMeshHit hit;
            if (NavMesh.SamplePosition(randomPoint, out hit, 2.0f, NavMesh.AllAreas))
            {
                if (!Physics.CheckSphere(hit.position, 0.5f, capasAEvitar))
                {
                   
                    GameObject prefabSeleccionado = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
                    PhotonNetwork.InstantiateRoomObject(
                        prefabSeleccionado.name, 
                        hit.position, 
                        Quaternion.Euler(0, Random.Range(0, 360), 0)
                    );
                    
                    return; 
                }
            }
        }
    }
}