using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{

    public float explosionRadius = 5f;
    public float explosionForce = 700f;
    public GameObject explosionEffect;
    public float delay = 3f;
    private float countdown;
    private bool hasExploded = false;
    private AudioSource grenadeAudio;
    public AudioClip explosionClip;
    // Start is called before the first frame update
    void Start()
    {
        countdown = delay;
        grenadeAudio = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        countdown -= Time.deltaTime;
        if (countdown <= 0f && !hasExploded)
        {
            Explode();
            hasExploded = true;
        }        
    }

    void Explode()
    {
        // Mostrar efecto de explosión
        Instantiate(explosionEffect, transform.position, transform.rotation);

        // Detectar objetos en el radio de explosión
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider nearbyObject in colliders)
        {
            AI ai = nearbyObject.GetComponent<AI>();
            if (ai != null)
            {
                ai.Die(); // Aplicar daño a la IA
            }
            Rigidbody rb = nearbyObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius);
            }
        }
        grenadeAudio.PlayOneShot(explosionClip);

        gameObject.GetComponent<BoxCollider>().enabled = false;
        gameObject.GetComponent<MeshRenderer>().enabled = false;
        // Destruir la granada después de la explosión
        Destroy(gameObject,delay*2);
    }
}
