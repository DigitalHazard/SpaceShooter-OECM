using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    private InputSystem_Actions inputActions;

    [SerializeField] float baseWorldSpeed;
    public float boostMultiplier = 5f;
    public float currentSpeed;

    private bool isPaused;

    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();

    private void Awake()
    {
        if (instance != null)
            Destroy(gameObject);
        else
            instance = this;

        inputActions = new InputSystem_Actions();
    }

    private void Start()
    {
        Time.timeScale = 0f;
    }

    private void Update()
    {
        currentSpeed = PlayerMovement.instance.isBoost ? baseWorldSpeed * boostMultiplier : baseWorldSpeed;
        
        if (inputActions.Player.Pause.WasPressedThisFrame() )
            Pause();
    }

    public void Pause()
    {
        if(UIController.instance.pausePanel.activeSelf == false)
        {
            UIController.instance.pausePanel.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            UIController.instance.pausePanel.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void GameOver()
    {
        StartCoroutine(GameOverScreen());
    }

    public void Instructions()
    {
        Time.timeScale = 1f;
    }

    IEnumerator GameOverScreen()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("GameOver");
    }
}
