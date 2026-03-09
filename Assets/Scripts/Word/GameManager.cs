using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 
using UnityEngine.SceneManagement;
using Unity.AI.Navigation; 
using TMPro;
using Photon.Pun; 
using Photon.Realtime;
using Hashtable = ExitGames.Client.Photon.Hashtable; // <--- IMPORTANTE PARA SINCRONIZAR DATOS

public class GameManager : MonoBehaviourPunCallbacks
{
    public static GameManager instance;

    [Header("--- AUDIO ---")]
    public AudioSource musicaFondo;

    [Header("--- 1. UI PANELES ---")]
    public GameObject initialPanel;      
    public GameObject inGameHUDPanel;    
    public GameObject gameOverCanvas;    

    [Header("--- 2. UI MENÚ PRINCIPAL ---")]
    public Button botonJugarOnline;       
    public TextMeshProUGUI textoBotonOnline; 
    public Button botonJugarOffline;      

    [Header("--- 3. UI HUD ---")]
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI grenadeAmmoText;
    public TextMeshProUGUI waveText;
    public TextMeshProUGUI enemyCountText;
    public TextMeshProUGUI livesText; 
    public Slider healthSlider;
    public Slider staminaSlider;

    [Header("--- 4. CONFIGURACIÓN ---")]
    public int maxLives = 3;
    public GameObject spectatorCamera; 
    
    // Variables internas
    private int currentLives;
    private int jugadoresConVidaEnSala; 

    [Header("--- 5. GENERADORES ---")]
    public NavMeshSurface navMeshSurface; 
    public GeneradorEdificios generadorProps; 
    public GeneradorEnemigos spawnerEnemigos; 
    public GeneradorItems spawnerItems; 

    [Header("--- 6. ESTADO JUEGO ---")]
    public int currentWave = 1;
    public float tiempoEntreRondas = 5f;
    private int enemiesToSpawn;
    private int enemigosVivos; 
    private bool cambiandoRonda = false; 
    private bool juegoTerminado = false; 
    private bool juegoIniciado = false; 
    
    [Header("--- 7. STATS JUGADOR ---")]
    public int pistolAmmo = 24; public int smgAmmo = 90; public int shotgunAmmo = 12; public int rifleAmmo = 60; public int sniperAmmo = 5; 
    public int grenadeAmmo = 3; public int health = 100; public float stamina = 100f; public float maxStamina = 100f;
    private int currentWeaponIndex = 0; 

    // CLAVES PARA LA SINCRONIZACIÓN EN LA NUBE
    private const string KEY_ENEMIGOS = "Enemigos";
    private const string KEY_RONDA = "Ronda";

    private void Awake()
    {
        if (instance == null) 
        { 
            instance = this; 
            transform.parent = null; 
            DontDestroyOnLoad(gameObject);
        }
        else { Destroy(gameObject); }
    }

    void Start()
    {
        juegoIniciado = false;
        juegoTerminado = false;

        // Audio
        if (musicaFondo != null)
        {
            musicaFondo.loop = true; 
            if (!musicaFondo.isPlaying) musicaFondo.Play();
        }
        
        MostrarMenuInicial();
        DesbloquearBotones();
        
        if (healthSlider != null) { healthSlider.maxValue = health; healthSlider.value = health; }
        if (staminaSlider != null) { staminaSlider.maxValue = maxStamina; staminaSlider.value = stamina; }
        if (spectatorCamera != null) spectatorCamera.SetActive(false);

        // Limpieza silenciosa al inicio
        if (PhotonNetwork.IsConnected)
        {
            StartCoroutine(ForzarDesconexionInicio());
        }
        else
        {
            if (textoBotonOnline != null) textoBotonOnline.text = "Jugar Online";
        }
    }

    IEnumerator ForzarDesconexionInicio()
    {
        BloquearBotones();
        if (textoBotonOnline != null) textoBotonOnline.text = "Iniciando...";
        PhotonNetwork.Disconnect();
        while(PhotonNetwork.IsConnected) yield return null;
        DesbloquearBotones();
        if (textoBotonOnline != null) textoBotonOnline.text = "Jugar Online";
    }

    // ========================================================================
    //                 SISTEMA ONLINE
    // ========================================================================

    public void ClickJugarOnline()
    {
        if (juegoIniciado) return;

        Debug.Log("BOTÓN ONLINE: Iniciando...");
        juegoIniciado = true;
        BloquearBotones();
        if (textoBotonOnline != null) textoBotonOnline.text = "Conectando...";

        PhotonNetwork.OfflineMode = false;
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("Conectado al Master.");
        if (textoBotonOnline != null) textoBotonOnline.text = "Entrando al Lobby...";
        if (PhotonNetwork.IsConnectedAndReady) PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        Debug.Log("En Lobby. Buscando sala...");
        if (textoBotonOnline != null) textoBotonOnline.text = "Buscando Sala...";
        if (PhotonNetwork.IsConnectedAndReady && PhotonNetwork.InLobby)
            PhotonNetwork.JoinOrCreateRoom("SalaGlobal", new RoomOptions { MaxPlayers = 4 }, TypedLobby.Default);
    }

    // ========================================================================
    //                 SISTEMA OFFLINE
    // ========================================================================

    public void ClickJugarOffline()
    {
        if (juegoIniciado) return;
        Debug.Log("BOTÓN OFFLINE: Iniciando...");
        juegoIniciado = true;
        BloquearBotones();
        StartCoroutine(ProcesoEntradaOffline());
    }

    IEnumerator ProcesoEntradaOffline()
    {
        if (PhotonNetwork.IsConnected)
        {
            PhotonNetwork.Disconnect();
            while (PhotonNetwork.IsConnected) yield return null; 
        }
        PhotonNetwork.OfflineMode = true;
        yield return null; 
        PhotonNetwork.JoinOrCreateRoom("SalaOffline", new RoomOptions { MaxPlayers = 1 }, TypedLobby.Default);
    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        if (juegoIniciado && !PhotonNetwork.InRoom)
        {
            juegoIniciado = false;
            DesbloquearBotones();
            if (textoBotonOnline != null) textoBotonOnline.text = "Reintentar";
        }
    }

    // ========================================================================
    //                     LÓGICA DE JUEGO Y SINCRONIZACIÓN
    // ========================================================================

    public override void OnJoinedRoom()
    {
        Debug.Log("¡DENTRO DE LA SALA! Empezando...");
        ComenzarPartida();
    }

    // ESTO ES LO NUEVO: Se ejecuta automáticamente cuando cambian los datos de la sala
    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        // Si la sala dice que han cambiado los enemigos, actualizamos el texto LOCALMENTE
        if (propertiesThatChanged.ContainsKey(KEY_ENEMIGOS))
        {
            enemigosVivos = (int)propertiesThatChanged[KEY_ENEMIGOS];
            ActualizarTextoEnemigos(enemigosVivos);
        }

        // Si la sala dice que ha cambiado la ronda...
        if (propertiesThatChanged.ContainsKey(KEY_RONDA))
        {
            currentWave = (int)propertiesThatChanged[KEY_RONDA];
            ActualizarTextoRonda();
        }
    }

    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Error Photon: " + message);
        juegoIniciado = false;
        DesbloquearBotones();
        if (textoBotonOnline != null) textoBotonOnline.text = "Error Sala";
    }

    void ComenzarPartida()
    {
        currentLives = maxLives;
        ActualizarTextoVidas();
        
        if (PhotonNetwork.IsMasterClient)
        {
            jugadoresConVidaEnSala = PhotonNetwork.CurrentRoom.PlayerCount;
            StartCoroutine(IniciarNivelSecuencial());
        }
        else
        {
            // SI NO SOY EL MASTER (Soy el jugador 2, 3...)
            // Tengo que leer cómo va la partida nada más entrar
            SincronizarDatosAlEntrar();
        }

        if (initialPanel != null) initialPanel.SetActive(false);
        if (inGameHUDPanel != null) inGameHUDPanel.SetActive(true);
        if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
        
        RespawnRoutineInicial();
    }

    // Función nueva para ponerse al día si entras tarde
    void SincronizarDatosAlEntrar()
    {
        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(KEY_ENEMIGOS))
        {
            enemigosVivos = (int)PhotonNetwork.CurrentRoom.CustomProperties[KEY_ENEMIGOS];
            ActualizarTextoEnemigos(enemigosVivos);
        }
        if (PhotonNetwork.CurrentRoom.CustomProperties.ContainsKey(KEY_RONDA))
        {
            currentWave = (int)PhotonNetwork.CurrentRoom.CustomProperties[KEY_RONDA];
            ActualizarTextoRonda();
        }
    }

    void RespawnRoutineInicial()
    {
        Vector3 posicionFija = new Vector3(0f, 1f, 0f); 
        PhotonNetwork.Instantiate("Personaje", posicionFija, Quaternion.identity);
    }

    IEnumerator IniciarNivelSecuencial()
    {
        if(juegoTerminado) yield break;

        // EL MASTER CALCULA Y PUBLICA EN LA NUBE
        CalcularCantidadEnemigos(); 
        enemigosVivos = enemiesToSpawn; 
        
        // Enviamos los datos a la nube para que todos los vean (incluido yo)
        ActualizarDatosEnRed(currentWave, enemigosVivos);

        if (spawnerEnemigos != null) spawnerEnemigos.enabled = false; 
        if (generadorProps != null) generadorProps.IniciarGeneracionSincronizada(); 
        
        yield return new WaitForSeconds(0.5f); 
        if (navMeshSurface != null) navMeshSurface.BuildNavMesh(); 
        yield return null; 

        if (spawnerItems != null) spawnerItems.GenerarItemsPorRonda(currentWave); 
        if (spawnerEnemigos != null) 
        { 
            spawnerEnemigos.enabled = true; 
            spawnerEnemigos.IniciarOleada(enemiesToSpawn); 
        } 
    }

    // Función auxiliar para subir datos a la "Pizarra" de Photon
    void ActualizarDatosEnRed(int ronda, int enemigos)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            Hashtable props = new Hashtable
            {
                { KEY_RONDA, ronda },
                { KEY_ENEMIGOS, enemigos }
            };
            PhotonNetwork.CurrentRoom.SetCustomProperties(props);
        }
    }

    // --- LOGICA DE MUERTE ENEMIGOS ---
    public void EnemigoEliminado() 
    { 
        // Solo el Master Client tiene autoridad para cambiar el contador global
        if (PhotonNetwork.IsMasterClient && !juegoTerminado) 
        {
            enemigosVivos--;
            if (enemigosVivos < 0) enemigosVivos = 0;
            
            // Subimos el nuevo dato a la nube.
            // Esto disparará OnRoomPropertiesUpdate en TODOS los jugadores automáticamente
            ActualizarDatosEnRed(currentWave, enemigosVivos);

            if (enemigosVivos <= 0) FinDeRondaDetectado();
        }
    }
    
    // Ya no necesitamos RPC para el contador, lo hace CustomProperties.
    // Mantenemos RPC solo para cosas de lógica visual o eventos.
    
    public void FinDeRondaDetectado() { if (!PhotonNetwork.IsMasterClient || juegoTerminado) return; if (cambiandoRonda) return; photonView.RPC("SincronizarCambioRondaRPC", RpcTarget.All); }
    [PunRPC] void SincronizarCambioRondaRPC() { if(!juegoTerminado) StartCoroutine(ProcesoCambioRonda()); }
    
    IEnumerator ProcesoCambioRonda() 
    { 
        cambiandoRonda = true; 
        yield return new WaitForSeconds(tiempoEntreRondas); 
        
        // Solo el Master aumenta la ronda y avisa
        if (PhotonNetwork.IsMasterClient)
        {
            currentWave++; 
            // El IniciarNivelSecuencial ya se encarga de subir los datos a la red
            yield return StartCoroutine(IniciarNivelSecuencial()); 
        }
        else
        {
            // Los clientes solo esperan
             yield return new WaitForSeconds(1f);
        }
        
        cambiandoRonda = false; 
    }

    public void RespawnPlayer() 
    { 
        if (juegoTerminado) return;
        currentLives--; 
        ActualizarTextoVidas(); 
        if (currentLives > 0) StartCoroutine(RespawnRoutine()); 
        else { ActivarModoEspectador(); photonView.RPC("NotificarMuerteDefinitivaRPC", RpcTarget.MasterClient); } 
    }

    IEnumerator RespawnRoutine() 
    { 
        if (spectatorCamera != null) spectatorCamera.SetActive(true); 
        yield return new WaitForSeconds(3f); 
        if (!juegoTerminado) 
        { 
            Vector3 posicionFija = new Vector3(0f, 1f, 0f); 
            PhotonNetwork.Instantiate("Personaje", posicionFija, Quaternion.identity); 
            if (spectatorCamera != null) spectatorCamera.SetActive(false); 
            ResetearStatsAlRenacer();
        } 
    }

    [PunRPC] void NotificarMuerteDefinitivaRPC() { jugadoresConVidaEnSala--; if (jugadoresConVidaEnSala <= 0) photonView.RPC("MostrarGameOverRPC", RpcTarget.All); }

    [PunRPC] void MostrarGameOverRPC() 
    { 
        juegoTerminado = true; 
        if (gameOverCanvas != null) gameOverCanvas.SetActive(true); 
        if (inGameHUDPanel != null) inGameHUDPanel.SetActive(false); 
        if (initialPanel != null) initialPanel.SetActive(false); 
        Cursor.lockState = CursorLockMode.None; Cursor.visible = true; 
    }

    private void Update()
    {
        if (juegoTerminado) return;
        if (ammoText != null) 
        {
            switch (currentWeaponIndex) {
                case 0: ammoText.text = pistolAmmo.ToString(); break;
                case 1: ammoText.text = smgAmmo.ToString(); break;
                case 2: ammoText.text = shotgunAmmo.ToString(); break;
                case 3: ammoText.text = rifleAmmo.ToString(); break;
                case 4: ammoText.text = sniperAmmo.ToString(); break;
                default: ammoText.text = "0"; break;
            }
        }
        if (grenadeAmmoText != null) grenadeAmmoText.text = grenadeAmmo.ToString();
        if (healthSlider != null) healthSlider.value = health;
        if (staminaSlider != null) staminaSlider.value = stamina;
    }

    public void ChangeWeapon(int weaponIndex) { currentWeaponIndex = weaponIndex; }    
    public void AddAmmo() { pistolAmmo += 12; smgAmmo += 30; shotgunAmmo += 4; rifleAmmo += 20; sniperAmmo += 2; }
    public void UsePistolAmmo(int amount = 1) { pistolAmmo = Mathf.Max(0, pistolAmmo - amount); }
    public void UseSMGAmmo(int amount = 1) { smgAmmo = Mathf.Max(0, smgAmmo - amount); }
    public void UseShotGunAmmo(int amount = 1) { shotgunAmmo = Mathf.Max(0, shotgunAmmo - amount); }
    public void UseRifleAmmo(int amount = 1) { rifleAmmo = Mathf.Max(0, rifleAmmo - amount); }
    public void UseSniperAmmo(int amount = 1) { sniperAmmo = Mathf.Max(0, sniperAmmo - amount); }
    public void GastarStamina(float cantidad) { stamina -= cantidad; if (stamina < 0) stamina = 0; }
    public void RecuperarStamina(float cantidad) { stamina += cantidad; if (stamina > maxStamina) stamina = maxStamina; }
    public void AddGrenadeAmmo(int amount) { grenadeAmmo += amount; }
    public void ActualizarVidaUI(int vidaActual) { health = vidaActual; if (healthSlider != null) healthSlider.value = health; }
    public int getCurrentWeaponIndex() { return currentWeaponIndex; }
    void ResetearStatsAlRenacer() { ActualizarVidaUI(100); pistolAmmo = 24; smgAmmo = 90; shotgunAmmo = 12; rifleAmmo = 60; sniperAmmo = 5; }
    void ActualizarTextoEnemigos(int cantidad) { if (enemyCountText != null) enemyCountText.text = "Enemigos: " + cantidad; }
    void ActualizarTextoRonda() { if (waveText != null) waveText.text = "Ronda: " + currentWave; }
    void CalcularCantidadEnemigos() { enemiesToSpawn = 4 + (currentWave * 2); }
    void ActualizarTextoVidas() { if (livesText != null) livesText.text = currentLives.ToString(); }
    void MostrarMenuInicial() { if (initialPanel != null) initialPanel.SetActive(true); if (inGameHUDPanel != null) inGameHUDPanel.SetActive(false); if (gameOverCanvas != null) gameOverCanvas.SetActive(false); }
    void BloquearBotones() { if (botonJugarOnline != null) botonJugarOnline.interactable = false; if (botonJugarOffline != null) botonJugarOffline.interactable = false; }
    void DesbloquearBotones() { if (botonJugarOnline != null) botonJugarOnline.interactable = true; if (botonJugarOffline != null) botonJugarOffline.interactable = true; }
    public void BotonSalir() { Application.Quit(); }
    void ActivarModoEspectador() { 
        if (spectatorCamera != null) 
            spectatorCamera.SetActive(true); 
            else { Camera[] cams = FindObjectsOfType<Camera>(); foreach(Camera c in cams) { if (c.gameObject.activeInHierarchy && c.gameObject.tag != "Player") return; } } }
}