using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class CameraSwitch : MonoBehaviourPunCallbacks
{
    [Header("Cámaras")]
    public Camera firstPersonCamera;
    public Camera thirdPersonCamera;
    private bool isFirstPerson = true;

    [Header("Referencias de Posición (Transforms vacíos)")]
    public Transform[] weaponsFistPerson;  // Dónde va el arma en 1ª persona
    public Transform[] weaponsThirdPerson; // Dónde va el arma en 3ª persona

    [Header("Armas Reales")]
    public GameObject[] weapons; // Los objetos reales del arma

    public void Start()
    {
        // Nos aseguramos de empezar en 1ª persona
        firstPersonCamera.enabled = true;
        thirdPersonCamera.enabled = false;

        ChangeWeaponsFirstPerson();
    }

    void Update()
    {
        if (photonView.IsMine)
        {            
            if (Input.GetKeyDown(KeyCode.V))
            {
                // 1. Cambiamos el estado
                isFirstPerson = !isFirstPerson;

                // 2. Activamos/Desactivamos cámaras
                firstPersonCamera.enabled = isFirstPerson;
                thirdPersonCamera.enabled = !isFirstPerson;

                // 3. Movemos las armas a la posición correcta
                if (isFirstPerson)
                {
                    ChangeWeaponsFirstPerson();
                }
                else
                {
                    ChangeWeaponsThirdPerson();
                }
            }
        }
    }

    public void ChangeWeaponsFirstPerson()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            // Verificamos que no nos salgamos del array (seguridad)
            if (i < weaponsFistPerson.Length && weapons[i] != null)
            {
                // Posición Global
                weapons[i].transform.position = weaponsFistPerson[i].position;
                
                // Rotación Global
                weapons[i].transform.rotation = weaponsFistPerson[i].rotation;
                
                // Escala Local (La escala siempre suele ser local)
                weapons[i].transform.localScale = weaponsFistPerson[i].localScale;
            }
        }
    }

    public void ChangeWeaponsThirdPerson()
    {
        for (int i = 0; i < weapons.Length; i++)
        {
            // Verificamos que no nos salgamos del array
            if (i < weaponsThirdPerson.Length && weapons[i] != null)
            {
                // Posición Global
                weapons[i].transform.position = weaponsThirdPerson[i].position;
                
                // Rotación Global
                weapons[i].transform.rotation = weaponsThirdPerson[i].rotation;
                
                // Escala Local
                weapons[i].transform.localScale = weaponsThirdPerson[i].localScale;
            }
        }
    }
}