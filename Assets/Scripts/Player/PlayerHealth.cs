using UnityEngine;
using Photon.Pun;

public class PlayerHealth : MonoBehaviourPunCallbacks
{
    public float maxHealth = 100f;
    private float currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    [PunRPC]
    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Debug.Log(photonView.Owner.NickName + " recibió " + amount + " de daño.");

        if (photonView.IsMine && GameManager.instance != null)
        {
            GameManager.instance.ActualizarVidaUI((int)currentHealth);
        }

        if (currentHealth <= 0) Die();
    }

    public void Heal(float amount)
    {
        if (!photonView.IsMine) return; // Solo cura si es MI personaje

        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;

        // Actualiza la barra en el GameManager
        if (GameManager.instance != null)
        {
            GameManager.instance.ActualizarVidaUI((int)currentHealth);
        }
    }

    void Die()
    {
        if (photonView.IsMine)
        {
            if (GameManager.instance != null) GameManager.instance.RespawnPlayer();
            PhotonNetwork.Destroy(gameObject);
        }
    }

    
}