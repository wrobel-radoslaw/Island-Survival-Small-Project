using UnityEngine;
using UnityEngine.SceneManagement;
using StarterAssets;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public GameObject settingsPanel;
    public GameObject inventoryUI;
    public GameObject crosshairUI;
    public GameObject resumeButton;
    public GameObject backgroundPanel;

    private AudioSource musicSource;
    private MonoBehaviour playerController;
    private StarterAssetsInputs _input;
    
    // Zmienna do Inventory
    private Inventory inventoryScript;
    private bool isPaused = false;


    void Start()
    {
        // 1. Znajduje muzykę po nazwie obiektu
        GameObject musicObj = GameObject.Find("MusicManager");
        if (musicObj != null) musicSource = musicObj.GetComponent<AudioSource>();

        // 2. Znajduje kontroler na graczu po nazwie obiektu
        GameObject playerObj = GameObject.Find("PlayerCapsule");
        if (playerObj != null) playerController = playerObj.GetComponent("FirstPersonController") as MonoBehaviour;
        if (playerObj != null) _input = playerObj.GetComponent<StarterAssetsInputs>();

        if (playerController != null)
        {
            float savedSens = PlayerPrefs.GetFloat("Sensitivity", 1.55f);
            ((FirstPersonController)playerController).RotationSpeed = savedSens;
        }

        // 3. Znajduje Inventory
        inventoryScript = FindAnyObjectByType<Inventory>();

        if (SceneManager.GetActiveScene().name == "Main Menu") 
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        Resume();
    }


    void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (inventoryScript != null && inventoryScript.container.activeInHierarchy)
            {
                inventoryScript.ForceCloseInventory();
                return;
            }

            if (isPaused)
            {
                if (settingsPanel.activeInHierarchy)
                {
                    settingsPanel.SetActive(false);

                    if (backgroundPanel != null) backgroundPanel.SetActive(true);
                    pauseMenuUI.SetActive(true);

                    EventSystem.current.SetSelectedGameObject(null);
                    if (resumeButton != null)
                    {
                        EventSystem.current.SetSelectedGameObject(resumeButton);
                    }
                    return;
                }
                // Jeśli w menu głównym pauzy, wróć do gry
                Resume();
            }
            else 
            {
                Pause();
            }
        }
    }


    public void Resume()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; 
        isPaused = false;

        if (musicSource != null) musicSource.UnPause();
        if (playerController != null) playerController.enabled = true;

        SettingsManager settings = FindAnyObjectByType<SettingsManager>();
        if (settings != null && settings.Sensitivity != null)
        {
            settings.SetSensitivity(PlayerPrefs.GetFloat("Sensitivity", 1.5f));
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        inventoryUI.SetActive(true);
        crosshairUI.SetActive(true);
        settingsPanel.SetActive(false);

        if (_input != null)
        {
            _input.cursorLocked = true;
            _input.cursorInputForLook = true;
        }
    }


    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; 
        isPaused = true;

        if (musicSource != null) musicSource.Pause();
        if (playerController != null) playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        inventoryUI.SetActive(false);
        crosshairUI.SetActive(false);

        if (_input != null)
        {
            _input.cursorLocked = false;
            _input.cursorInputForLook = false;
        }
    }


    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu"); 
    }
}