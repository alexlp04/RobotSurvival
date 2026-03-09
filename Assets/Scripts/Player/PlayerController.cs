using UnityEngine;
using Photon.Pun;
using UnityEngine.Rendering;

public class PlayerController : MonoBehaviourPunCallbacks
{
    [Header("--- ROTACIÓN Y CUERPO ---")]
    public float mouseSensitivity = 80f;
    public Transform playerBody;       
    public GameObject visualModel;     // Tu esqueleto/malla (para ocultarlo a la cámara)

    [Header("--- CÁMARA FPS ---")]
    public Camera firstPersonCamera;
    private float xRotation = 0f;      

    [Header("--- ARMAS ---")]
    public GameObject[] weapons;       
    public Transform[] posArmasFPS;    // Solo necesitamos las posiciones de FPS

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        // Si NO es mi jugador, apago la cámara y salgo
        if (!photonView.IsMine)
        {
            if(firstPersonCamera) firstPersonCamera.enabled = false;
            return;
        }

        // --- INICIALIZACIÓN PROPIA (Solo ocurre si es MÍO) ---

        // 1. Asegurar cámara encendida
        if(firstPersonCamera) firstPersonCamera.enabled = true;

        // 2. Configurar el cuerpo en modo "Solo Sombra"
        // Esto hace que tú no te veas a ti mismo (para no ver el interior de la cabeza)
        // pero sí veas tu sombra en el suelo. Los demás te ven normal.
        if (visualModel != null)
        {
            Renderer[] renderers = visualModel.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            }
        }

        // 3. Colocar las armas en posición FPS y emparentarlas
        InicializarArmas();
    }

    void Update()
    {
        if (!photonView.IsMine) return;

        // --- ROTACIÓN RATÓN ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        // Rotamos la CÁMARA arriba/abajo
        firstPersonCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotamos el CUERPO a los lados
        playerBody.Rotate(Vector3.up * mouseX);
    }

    void InicializarArmas()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            // Verificamos que existan el arma y la posición correspondiente
            if (i < posArmasFPS.Length && weapons[i] != null && posArmasFPS[i] != null)
            {
                // Colocamos el arma
                weapons[i].transform.position = posArmasFPS[i].position;
                weapons[i].transform.rotation = posArmasFPS[i].rotation;
                
                // La hacemos hija del transform FPS para que se mueva con la cámara
                weapons[i].transform.SetParent(posArmasFPS[i]);
            }
        }
    }
}