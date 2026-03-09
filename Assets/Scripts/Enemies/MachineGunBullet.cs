using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun; // Necesario para RPCs

public class MachineGunBullet : MonoBehaviour
{
    public float damage = 3f;

    private void OnCollisionEnter(Collision collision)
    {
        // 1. Verificamos si hemos chocado con un Jugador
        if (collision.gameObject.CompareTag("Player"))
        {
            PhotonView targetPV = collision.gameObject.GetComponentInParent<PhotonView>();

            if (targetPV != null)
            {
                targetPV.RPC("TakeDamage", RpcTarget.All, damage);
            }

            Destroy(gameObject);
        }
        // Opcional: Si choca con el suelo o paredes (que no sean enemigos), también se destruye
        else if (!collision.gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }
    }
}