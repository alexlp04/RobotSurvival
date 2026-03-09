using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractions : MonoBehaviour
{
    public Transform respawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("GunAmmo"))
        {
            AmmoBox caja = other.GetComponent<AmmoBox>();
            GameManager.instance.AddAmmo();
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("GrenadeAmmo"))
        {
            AmmoBox caja = other.GetComponent<AmmoBox>();
            GameManager.instance.AddGrenadeAmmo(caja.ammoAmount);
            Debug.Log("Granadas recogidas. Total: " + GameManager.instance.grenadeAmmo);
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("HealthPack"))
        {
            // 1. Buscamos el componente PlayerHealth que ESTE jugador tiene pegado
            PlayerHealth miSalud = GetComponent<PlayerHealth>();

            // 2. Si lo encontramos (que debería, porque somos el jugador), nos curamos
            if (miSalud != null)
            {
                miSalud.Heal(20); // <--- AHORA SÍ FUNCIONA
                Debug.Log("Salud recuperada.");
            }
            else
            {
                Debug.LogError("¡No encuentro el script PlayerHealth en el jugador!");
            }
            
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("DeathZone"))
        {
            GameManager.instance.RespawnPlayer();
            GetComponent<CharacterController>().enabled = false;
            gameObject.transform.position = respawnPoint.position;
            GetComponent<CharacterController>().enabled = true;
        }
        
            
       
    }
}