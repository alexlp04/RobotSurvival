using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 1. Comprobamos si el objeto golpeado tiene un padre
            if (collision.transform.parent != null)
            {
                // Destruimos el GameObject del padre (esto destruye al padre y a todos sus hijos)
                Destroy(collision.transform.parent.gameObject);
            }
            else
            {
                // Si no tiene padre (es el objeto raíz), destruimos el objeto golpeado directamente
                Destroy(collision.gameObject);
            }

            // Opcional: Destruir la bala también para que no atraviese
            Destroy(gameObject);
        }
    }
}