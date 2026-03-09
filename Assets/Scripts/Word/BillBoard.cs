using UnityEngine;

public class BillBoard : MonoBehaviour
{
    private Camera mainCamera;

    void Start()
    {
        // Busca la cámara principal automáticamente
        mainCamera = Camera.main;
    }

    // Usamos LateUpdate para que se mueva DESPUÉS de que la cámara se haya movido
    void LateUpdate()
    {
        if (mainCamera != null)
        {
            // Opción A: Mirar a la cámara (a veces invierte el texto)
            // transform.LookAt(transform.position + mainCamera.transform.forward);
            
            // Opción B (MEJOR): Copiar la rotación de la cámara
            // Esto asegura que la barra siempre esté perfectamente alineada con tu pantalla
            transform.rotation = mainCamera.transform.rotation;
        }
    }
}