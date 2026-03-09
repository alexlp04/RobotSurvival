using UnityEngine;
using Photon.Pun;
using System.Collections;

[RequireComponent(typeof(LineRenderer))]
public class WeaponLogic : MonoBehaviourPunCallbacks
{
    [Header("Estadísticas")]
    public float damage = 10f;          
    public float range = 100f;          
    public float fireRate = 0.5f;       
    public int ammoCost = 1;            

    [Header("Configuración Específica")]
    public bool isShotgun = false;      
    public int pellets = 8;             
    public float shotgunSpread = 0.05f; 

    [Header("Visuales")]
    public float impactForce = 60f;
    public AudioSource audioSource;
    public AudioClip shootSound;
    public LayerMask hitLayers;
    public Transform firePoint; 

    private float nextTimeToFire = 0f;
    private LineRenderer lineRenderer; 

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }

    void Update()
    {
        if (photonView.IsMine)
        {
            int currentAmmo = GetAmmoFromGameManager();

            bool puedeDisparar = Time.time >= nextTimeToFire && 
                                 currentAmmo >= ammoCost && 
                                 Time.timeScale != 0f;

            if (puedeDisparar && Input.GetButton("Fire1")) 
            {
                nextTimeToFire = Time.time + fireRate;
                Shoot();
            }
        }
    }

    void Shoot()
    {
        // 1. Restar Munición
        if (GameManager.instance != null)
        {
            DeductAmmoFromGameManager();
        }

        // 2. OBTENER PUNTO OBJETIVO (LA MAGIA DE LA PUNTERÍA)
        Camera camaraActiva = Camera.main;
        
        if (camaraActiva == null) return;

        // Lanzamos un rayo desde el centro de la pantalla
        Ray rayoCamara = camaraActiva.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hitCamara;
        Vector3 puntoObjetivo;

        // Si el rayo de la cámara choca con algo, ese es nuestro objetivo.
        if (Physics.Raycast(rayoCamara, out hitCamara, range, hitLayers))
        {
            puntoObjetivo = hitCamara.point;
        }
        else
        {
            puntoObjetivo = rayoCamara.GetPoint(range);
        }

        // 3. CALCULAR DIRECCIÓN REAL DEL DISPARO
        Vector3 origenReal = firePoint.position;
        Vector3 direccionReal = (puntoObjetivo - origenReal).normalized;

        // 4. Lógica de Disparo
        if (isShotgun)
        {
            for (int i = 0; i < pellets; i++)
            {
                // Aplicamos dispersión sobre la dirección calculada
                float xSpread = Random.Range(-shotgunSpread, shotgunSpread);
                float ySpread = Random.Range(-shotgunSpread, shotgunSpread);
                
                // Calculamos dispersión relativa a la dirección del disparo
                Vector3 spreadDir = direccionReal + (camaraActiva.transform.right * xSpread) + (camaraActiva.transform.up * ySpread);
                
                ProcesarDisparo(origenReal, spreadDir.normalized);
            }
        }
        else
        {
            ProcesarDisparo(origenReal, direccionReal);
        }
    }

    // --- EL RESTO ES IGUAL ---

    int GetAmmoFromGameManager()
    {
        if (GameManager.instance == null) return 0;
        switch (GameManager.instance.getCurrentWeaponIndex())
        {
            case 0: return GameManager.instance.pistolAmmo;
            case 1: return GameManager.instance.smgAmmo;
            case 2: return GameManager.instance.shotgunAmmo;
            case 3: return GameManager.instance.rifleAmmo;
            case 4: return GameManager.instance.sniperAmmo;
            default: return 0;
        }
    }

    void DeductAmmoFromGameManager()
    {
        switch (GameManager.instance.getCurrentWeaponIndex())
        {
            case 0: GameManager.instance.UsePistolAmmo(ammoCost); break;
            case 1: GameManager.instance.UseSMGAmmo(ammoCost); break;
            case 2: GameManager.instance.UseShotGunAmmo(ammoCost); break;
            case 3: GameManager.instance.UseRifleAmmo(ammoCost); break;
            case 4: GameManager.instance.UseSniperAmmo(ammoCost); break;
        }
    }

void ProcesarDisparo(Vector3 origin, Vector3 direction)
    {
        RaycastHit hit;
        Vector3 hitPoint;

        if (Physics.Raycast(origin, direction, out hit, range, hitLayers))
        {
            hitPoint = hit.point;
            PhotonView targetPV = hit.transform.GetComponentInParent<PhotonView>();
            if (targetPV != null) targetPV.RPC("TakeDamage", RpcTarget.All, damage);
            
            if (hit.rigidbody != null) 
                hit.rigidbody.AddForceAtPosition(direction * impactForce, hit.point, ForceMode.Impulse);
        }
        else 
        {
            hitPoint = origin + (direction * range);
        }

        // Llamamos al efecto visual
        photonView.RPC("ShootVisualsRPC", RpcTarget.All, origin, hitPoint);
    }

    [PunRPC]
    public void ShootVisualsRPC(Vector3 startPos, Vector3 endPos)
    {
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
        StartCoroutine(RenderTrace(startPos, endPos));
    }

    IEnumerator RenderTrace(Vector3 start, Vector3 end)
    {
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);
        yield return new WaitForSeconds(0.05f);
        lineRenderer.enabled = false;
    }
}