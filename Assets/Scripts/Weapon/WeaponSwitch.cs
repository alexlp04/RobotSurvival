using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun; 

public class WeaponSwitch : MonoBehaviourPunCallbacks
{
    [Header("IMPORTANTE: Orden de Array")]
    [Tooltip("0:Pistola, 1:SMG, 2:Escopeta, 3:Rifle, 4:Sniper")]
    public GameObject[] weapons;
    
    private int currentWeaponIndex = 0;

    void Start()
    {
        // Al iniciar, sincronizamos el arma inicial
        if (photonView.IsMine)
        {
            // Forzamos la actualización visual y lógica al empezar
            photonView.RPC("CambiarArmaRPC", RpcTarget.AllBuffered, currentWeaponIndex);
        }
    }

    void Update()
    {
        if (photonView.IsMine) 
        {
            int armaPrevia = currentWeaponIndex;

            // --- Lógica Scroll ---
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0f) 
            {
                if (currentWeaponIndex >= weapons.Length - 1) currentWeaponIndex = 0;
                else currentWeaponIndex++;
            }
            else if (scroll < 0f)
            {
                if (currentWeaponIndex <= 0) currentWeaponIndex = weapons.Length - 1;
                else currentWeaponIndex--;
            }

            // --- Lógica Teclas ---
            if (Input.GetKeyDown(KeyCode.Alpha1)) currentWeaponIndex = 0;
            if (Input.GetKeyDown(KeyCode.Alpha2) && weapons.Length >= 2) currentWeaponIndex = 1;
            if (Input.GetKeyDown(KeyCode.Alpha3) && weapons.Length >= 3) currentWeaponIndex = 2;
            if (Input.GetKeyDown(KeyCode.Alpha4) && weapons.Length >= 4) currentWeaponIndex = 3;
            if (Input.GetKeyDown(KeyCode.Alpha5) && weapons.Length >= 5) currentWeaponIndex = 4;

            // --- Si hubo cambio, avisar a la red ---
            if (armaPrevia != currentWeaponIndex)
            {
                photonView.RPC("CambiarArmaRPC", RpcTarget.AllBuffered, currentWeaponIndex);
            }
        }
    }

    [PunRPC]
    void CambiarArmaRPC(int indexArmaNueva)
    {
        currentWeaponIndex = indexArmaNueva;

        // 1. Activar/Desactivar modelos visuales (Para todos)
        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] != null)
            {
                // Solo activamos el que coincide con el índice
                weapons[i].SetActive(i == indexArmaNueva);
            }
        }

        // 2. Actualizar datos en GameManager (SOLO LOCALMENTE)
        // Si yo soy el dueño, le digo a MI GameManager que cambie la munición en pantalla
        if (photonView.IsMine && GameManager.instance != null)
        {
            // CORRECCIÓN: Usamos directamente la variable indexArmaNueva.
            // No hace falta preguntar al WeaponLogic.
            GameManager.instance.ChangeWeapon(indexArmaNueva);
        }
    }
}