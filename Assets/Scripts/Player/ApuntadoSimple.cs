using UnityEngine;

public class ApuntadoSimple : MonoBehaviour
{
    [Header("Referencias")]
    public Transform weaponPivot; // El objeto "Hombro" (Padre del arma)
    public Camera mainCamera;     // Tu cámara

    [Header("Ajustes")]
    public float distanciaApuntado = 30f; // A qué distancia convergen la mira y el cañón
    public float velocidadGiro = 20f;     // Que tan rápido sigue a la cámara

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        // Seguridad
        if (mainCamera == null || !mainCamera.gameObject.activeInHierarchy) mainCamera = Camera.main;
        if (weaponPivot == null || mainCamera == null) return;

        // 1. CALCULAMOS EL PUNTO IMAGINARIO
        // "El punto está 30 metros delante de donde mira la cámara"
        Vector3 puntoObjetivo = mainCamera.transform.position + (mainCamera.transform.forward * distanciaApuntado);

        // 2. CALCULAMOS LA DIRECCIÓN
        // Desde el hombro hacia ese punto imaginario
        Vector3 direccion = (puntoObjetivo - weaponPivot.position).normalized;

        // 3. ROTACIÓN
        Quaternion rotacionDeseada = Quaternion.LookRotation(direccion);

        // 4. APLICAMOS
        // Usamos Slerp para que sea un poquito suave, o igualalo directamente si quieres que sea instantáneo
        weaponPivot.rotation = Quaternion.Slerp(weaponPivot.rotation, rotacionDeseada, Time.deltaTime * velocidadGiro);
    }
}