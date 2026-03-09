using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class ThrowGranade : MonoBehaviourPunCallbacks
{
    public Transform spawnPoint;
    public GameObject grenadePrefab;

    [Header("Fuerzas (Parábola)")]
    public float throwForce = 15f;       // Fuerza hacia adelante
    public float throwUpwardForce = 5f;  // Fuerza hacia arriba (esto crea el arco)

    public float throwRate = 1f;
    private float nextThrowTime = 0f;

    [Header("Animación")]
    public Animator throwAnimator;
    // Tiempo que tarda el brazo en ir hacia atrás y volver adelante antes de soltar
    public float delayLanzamiento = 0.3f; 

    void Update()
    {

        if (photonView.IsMine && Input.GetButtonDown("Fire2") && Time.time >= nextThrowTime && Time.timeScale != 0f && GameManager.instance.grenadeAmmo > 0)
        {
            StartCoroutine(LanzarSecuencia());
            nextThrowTime = Time.time + throwRate;
        }
    }

    IEnumerator LanzarSecuencia()
    {
        // 1. Encendemos la animación
        if(throwAnimator != null) 
        {
            throwAnimator.SetBool("IsThrowing", true);
        }

        // 2. Esperamos a que la mano llegue al punto de lanzamiento
        yield return new WaitForSeconds(delayLanzamiento);

        // 3. Instanciamos la granada con física
        Throw();

        // 4. Apagamos la animación para que pueda volver a Idle
        // (Unity detectará el cambio y hará la transición de vuelta cuando termine el clip)
        if(throwAnimator != null) 
        {
            throwAnimator.SetBool("IsThrowing", false);
        }
    }

    void Throw()
    {
        GameObject newGrenade = Instantiate(grenadePrefab, spawnPoint.position, spawnPoint.rotation);
        Rigidbody rb = newGrenade.GetComponent<Rigidbody>();
        
        if (rb != null)
        {
            // --- CÁLCULO DE LA PARÁBOLA ---
            // Sumamos el vector hacia adelante + el vector hacia arriba
            Vector3 fuerzaFinal = (spawnPoint.forward * throwForce) + (Vector3.up * throwUpwardForce);

            // Aplicamos la fuerza
            rb.AddForce(fuerzaFinal, ForceMode.VelocityChange);
        }
        
        GameManager.instance.grenadeAmmo--;
    }
}