using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using UnityEngine.Rendering; // <--- NECESARIO para tocar las sombras

public class CameraLook : MonoBehaviourPunCallbacks
{
    [Header("Configuración de Rotación")]
    public float mouseSensitivity = 80f;
    public Transform playerBody;   // Arrastra aquí el objeto Padre (Player)

    [Header("Configuración Visual")]
    public GameObject visualModel; // Arrastra aquí tu malla/cuerpo (Skin)
    
    private float xRotation = 0f;
    private Camera myCam;

    void Start()
    {
        myCam = GetComponent<Camera>();

        // -----------------------------------------------------
        // 1. SI NO ES MI JUGADOR (Es un enemigo en la red)
        // -----------------------------------------------------
        if (!photonView.IsMine)       
        { 
            if(myCam) myCam.enabled = false;
            
            AudioListener listener = GetComponent<AudioListener>();
            if(listener) listener.enabled = false;
            
            return; 
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        xRotation = 0f; 
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        ConfigurarSombraCuerpo();
    }

    void Update()
    {
        if (photonView.IsMine)       
        { 
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

            if (playerBody != null)
            {
                playerBody.Rotate(Vector3.up * mouseX);  
            }
        }      
    }

    void ConfigurarSombraCuerpo()
    {
        if (visualModel != null)
        {
            Renderer[] renderers = visualModel.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                r.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            }
        }
    }
}