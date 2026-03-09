using UnityEngine;

public class EnemyWeapon : MonoBehaviour
{
    [Header("Configuración del Arma")]
    public GameObject bulletPrefab;
    public Transform spawnPoint;
    public float fuerzaBala = 20f;
    public float tiempoEntreDisparos = 2f;

    [Header("Efectos")]
    public ParticleSystem efectoDisparo;

    private float siguienteDisparo = 0f;

    private AudioSource enemyGunAudio;
    public AudioClip enemyGunShotClip;

    void Start()
    {
        enemyGunAudio = GetComponent<AudioSource>();
    }

    // Esta función la llamará la AI. Recibe el objetivo para saber dónde apuntar la bala.
    public void IntentarDisparar(Transform objetivo)
    {
        // Controlamos el tiempo (Cooldown) aquí dentro
        if (Time.time >= siguienteDisparo)
        {
            Disparar(objetivo);
            siguienteDisparo = Time.time + tiempoEntreDisparos;
        }
    }

    private void Disparar(Transform objetivo)
    {
        // 1. Efecto Visual
        if (efectoDisparo != null) efectoDisparo.Play();

        // 2. Lógica de la Bala
        if (bulletPrefab != null && spawnPoint != null)
        {

            enemyGunAudio.PlayOneShot(enemyGunShotClip);
            // Apuntamos el cañón un poco por encima de los pies del jugador
            spawnPoint.LookAt(objetivo.position);

            GameObject balaActual = Instantiate(bulletPrefab, spawnPoint.position, spawnPoint.rotation);
            Rigidbody rb = balaActual.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.AddForce(spawnPoint.forward * fuerzaBala, ForceMode.Impulse);
                Destroy(balaActual, 3f); // Limpieza automática
            }
        }
    }

    public void DetenerEfectos()
    {
        // Si el efecto existe y está sonando/reproduciéndose, lo paramos
        if (efectoDisparo != null && efectoDisparo.isPlaying)
        {
            efectoDisparo.Stop();
        }
    }
}