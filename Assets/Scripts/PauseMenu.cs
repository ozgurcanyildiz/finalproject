using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuUI;
    [SerializeField] private TextMeshProUGUI muteButtonText;

    public static bool IsPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
            {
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
        IsPaused = false;
    }

    void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        IsPaused = true;
    }

    public void MuteGame()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMute();
            if (AudioListener.volume == 0)
            {
                muteButtonText.text = "Unmute";
            }
            else
            {
                muteButtonText.text = "Mute";
            }
        }
    }

    public void LoadMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void QuitGame()
    {
        Debug.Log("Oyundan çýkýldý.");
        Application.Quit();
    }
}